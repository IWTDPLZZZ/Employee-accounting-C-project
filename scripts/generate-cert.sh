#!/usr/bin/env bash
set -euo pipefail

SERVER_IP="${1:-127.0.0.1}"
CERT_PASSWORD="${2:-}"
OUT_DIR="${3:-./certs}"

if [ -z "$CERT_PASSWORD" ] && [ -f ".env" ]; then
    CERT_PASSWORD="$(grep -E '^CERT_PASSWORD=' .env | head -n 1 | cut -d '=' -f2- | tr -d '\r' || true)"
fi

if [ -z "$CERT_PASSWORD" ]; then
    echo "Usage: $0 <SERVER_IP> <CERT_PASSWORD> [OUT_DIR]"
    exit 1
fi

mkdir -p "$OUT_DIR"

SAN="DNS:localhost,IP:127.0.0.1"
if [ "$SERVER_IP" != "127.0.0.1" ]; then
    SAN="${SAN},IP:${SERVER_IP}"
fi

CNF_FILE="${OUT_DIR}/openssl.cnf"
KEY_FILE="${OUT_DIR}/server.key"
CRT_FILE="${OUT_DIR}/server.crt"
PFX_FILE="${OUT_DIR}/server.pfx"

cat > "$CNF_FILE" <<EOF
[req]
default_bits = 2048
prompt = no
default_md = sha256
x509_extensions = v3_req
distinguished_name = dn

[dn]
CN = ${SERVER_IP}

[v3_req]
subjectAltName = ${SAN}
basicConstraints = CA:FALSE
keyUsage = digitalSignature, keyEncipherment
extendedKeyUsage = serverAuth
EOF

openssl req -x509 -nodes -days 365 -newkey rsa:2048 \
    -keyout "$KEY_FILE" \
    -out "$CRT_FILE" \
    -config "$CNF_FILE" >/dev/null 2>&1

openssl pkcs12 -export \
    -out "$PFX_FILE" \
    -inkey "$KEY_FILE" \
    -in "$CRT_FILE" \
    -passout "pass:${CERT_PASSWORD}"

rm -f "$KEY_FILE" "$CNF_FILE"
chmod 644 "$CRT_FILE" "$PFX_FILE"

FINGERPRINT="$(openssl x509 -in "$CRT_FILE" -noout -fingerprint -sha256 | cut -d '=' -f2)"
echo "Generated:"
echo "  Server PFX: $PFX_FILE"
echo "  Client CRT: $CRT_FILE"
echo "  SHA-256 Thumbprint: $FINGERPRINT"
