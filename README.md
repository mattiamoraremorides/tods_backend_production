# TODS Backend API

Backend API per il sistema TODS con integrazione SOAP.

## Funzionalità

- API RESTful per operazioni PDA
- Integrazione con servizi SOAP
- Modalità mock configurabile per sviluppo
- Validazione dati con Data Annotations
- Documentazione Swagger

## Struttura Progetto

```
TodsApi.WebApi/
├── Controllers/        # Controller API REST
├── DTOs/              # Data Transfer Objects
├── Responses/         # Modelli di risposta
├── Services/          # Servizi (SoapService)
└── Program.cs         # Configurazione applicazione
```

## Esecuzione con Docker

### Prerequisiti

- Docker
- Docker Compose

### Build e avvio

```bash
# Build dell'immagine
docker-compose build

# Avvio del container
docker-compose up -d

# Visualizza i log
docker-compose logs -f tods-api
```

### Stop del container

```bash
docker-compose down
```

## API Endpoints

Tutte le API sono documentate su Swagger UI. Principali endpoints:

- `POST /api/PDS/GetDescriptionOperationForPDS` - Descrizione operazione
- `POST /api/PDS/GetTypeOperationPDA` - Tipo operazione
- `POST /api/PDS/StartActivity` - Avvia attività
- `POST /api/PDS/EndActivity` - Termina attività
- `POST /api/PDS/Production` - Gestione produzione
- `POST /api/PDS/OperationState` - Stato operazione
- `POST /api/PDS/PauseProduction` - Pausa produzione
- `POST /api/PDS/ChangeGroup` - Cambio gruppo
- `POST /api/PDS/EasyConfiguration` - Configurazione
