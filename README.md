# Agentie Turism API

API REST pentru gestiunea unei agentii de turism - Proiect Baze de Date

## Cerinte sistem

- Ubuntu 20.04+ / Debian 10+
- .NET SDK 8.0
- PostgreSQL 12+

## Instalare rapida (Ubuntu)

```bash
cd cerinta7_backend
chmod +x setup.sh
./setup.sh
```

Scriptul va instala automat:
- .NET SDK 8.0
- PostgreSQL
- Va crea si popula baza de date

## Instalare manuala

### 1. Instaleaza .NET SDK 8.0

```bash
wget https://packages.microsoft.com/config/ubuntu/$(lsb_release -rs)/packages-microsoft-prod.deb -O packages-microsoft-prod.deb
sudo dpkg -i packages-microsoft-prod.deb
rm packages-microsoft-prod.deb
sudo apt-get update
sudo apt-get install -y dotnet-sdk-8.0
```

### 2. Instaleaza PostgreSQL

```bash
sudo apt-get update
sudo apt-get install -y postgresql postgresql-contrib
sudo systemctl start postgresql
sudo systemctl enable postgresql
```

### 3. Configureaza baza de date

```bash
# Seteaza parola pentru postgres
sudo -u postgres psql -c "ALTER USER postgres PASSWORD 'postgres';"

# Creeaza baza de date
sudo -u postgres psql -c "CREATE DATABASE agentie_turism;"

# Populeaza cu date de test
sudo -u postgres psql -d agentie_turism -f ../cerinta3_creare_tabele.sql
```

### 4. Instaleaza dependintele si ruleaza

```bash
cd cerinta7_backend
dotnet restore
dotnet run
```

## Utilizare

Dupa pornire, aplicatia este disponibila la:
- **Swagger UI**: http://localhost:5000
- **API**: http://localhost:5000/api/

### Endpoints disponibile

| Entitate | GET all | GET by ID | POST | PUT | DELETE |
|----------|---------|-----------|------|-----|--------|
| Clienti | /api/Clienti | /api/Clienti/{id} | /api/Clienti | /api/Clienti/{id} | /api/Clienti/{id} |
| Destinatii | /api/Destinatii | /api/Destinatii/{id} | /api/Destinatii | /api/Destinatii/{id} | /api/Destinatii/{id} |
| Hoteluri | /api/Hoteluri | /api/Hoteluri/{id} | /api/Hoteluri | /api/Hoteluri/{id} | /api/Hoteluri/{id} |
| Transport | /api/Transport | /api/Transport/{id} | /api/Transport | /api/Transport/{id} | /api/Transport/{id} |
| Angajati | /api/Angajati | /api/Angajati/{id} | /api/Angajati | /api/Angajati/{id} | /api/Angajati/{id} |
| Pachete | /api/Pachete | /api/Pachete/{id} | /api/Pachete | /api/Pachete/{id} | /api/Pachete/{id} |
| Rezervari | /api/Rezervari | /api/Rezervari/{id} | /api/Rezervari | /api/Rezervari/{id} | /api/Rezervari/{id} |
| Plati | /api/Plati | /api/Plati/{id} | /api/Plati | /api/Plati/{id} | /api/Plati/{id} |

## Configurare

Conexiunea la baza de date se configureaza in appsettings.json:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=agentie_turism;Username=postgres;Password=postgres"
  }
}
```

## Structura proiect

```
cerinta7_backend/
├── Controllers/          # Controllere API
├── Data/                 # DbContext
├── Models/               # Entitati
├── appsettings.json      # Configurare
├── Program.cs            # Entry point
└── setup.sh              # Script instalare
```
