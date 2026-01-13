#!/bin/bash

# =============================================================================
# Script de instalare - Agentie Turism API
# Pentru Ubuntu/Debian
# =============================================================================

set -e

echo "============================================"
echo "  Instalare Agentie Turism API"
echo "============================================"

# Culori pentru output
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
NC='\033[0m' # No Color

# Functie pentru a verifica daca o comanda exista
command_exists() {
    command -v "$1" >/dev/null 2>&1
}

# 1. Instaleaza .NET SDK 8.0
echo -e "\n${YELLOW}[1/4] Verificare .NET SDK 8.0...${NC}"
if command_exists dotnet && dotnet --list-sdks | grep -q "8.0"; then
    echo -e "${GREEN}✓ .NET SDK 8.0 este deja instalat${NC}"
else
    echo "Instalare .NET SDK 8.0..."
    wget https://packages.microsoft.com/config/ubuntu/$(lsb_release -rs)/packages-microsoft-prod.deb -O packages-microsoft-prod.deb
    sudo dpkg -i packages-microsoft-prod.deb
    rm packages-microsoft-prod.deb
    sudo apt-get update
    sudo apt-get install -y dotnet-sdk-8.0
    echo -e "${GREEN}✓ .NET SDK 8.0 instalat${NC}"
fi

# 2. Instaleaza PostgreSQL
echo -e "\n${YELLOW}[2/4] Verificare PostgreSQL...${NC}"
if command_exists psql; then
    echo -e "${GREEN}✓ PostgreSQL este deja instalat${NC}"
else
    echo "Instalare PostgreSQL..."
    sudo apt-get update
    sudo apt-get install -y postgresql postgresql-contrib
    sudo systemctl start postgresql
    sudo systemctl enable postgresql
    echo -e "${GREEN}✓ PostgreSQL instalat${NC}"
fi

# 3. Configureaza baza de date
echo -e "\n${YELLOW}[3/4] Configurare baza de date...${NC}"

# Seteaza parola pentru postgres (default: postgres)
DB_PASSWORD="${DB_PASSWORD:-postgres}"
DB_NAME="agentie_turism"
DB_USER="postgres"

# Verifica daca PostgreSQL ruleaza
sudo systemctl start postgresql

# Seteaza parola pentru userul postgres
sudo -u postgres psql -c "ALTER USER postgres PASSWORD '$DB_PASSWORD';" 2>/dev/null || true

# Creeaza baza de date daca nu exista
sudo -u postgres psql -c "SELECT 1 FROM pg_database WHERE datname = '$DB_NAME'" | grep -q 1 || \
    sudo -u postgres psql -c "CREATE DATABASE $DB_NAME;"

echo "Populare baza de date cu date de test..."

# Ruleaza scriptul SQL pentru creare tabele si date
SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
sudo -u postgres psql -d $DB_NAME -f "$SCRIPT_DIR/../cerinta3_creare_tabele.sql"

echo -e "${GREEN}✓ Baza de date configurata si populata${NC}"

# 4. Instaleaza dependintele .NET si ruleaza aplicatia
echo -e "\n${YELLOW}[4/4] Instalare dependinte .NET...${NC}"
cd "$SCRIPT_DIR"
dotnet restore
echo -e "${GREEN}✓ Dependinte instalate${NC}"

# Afiseaza instructiuni finale
echo -e "\n${GREEN}============================================${NC}"
echo -e "${GREEN}  Instalare completa!${NC}"
echo -e "${GREEN}============================================${NC}"
echo ""
echo "Pentru a porni aplicatia, ruleaza:"
echo -e "  ${YELLOW}cd cerinta7_backend && dotnet run${NC}"
echo ""
echo "Apoi deschide in browser:"
echo -e "  ${YELLOW}http://localhost:5000${NC}"
echo ""
echo "Credentiale baza de date:"
echo "  Host: localhost"
echo "  Port: 5432"
echo "  Database: $DB_NAME"
echo "  User: $DB_USER"
echo "  Password: $DB_PASSWORD"
echo ""
