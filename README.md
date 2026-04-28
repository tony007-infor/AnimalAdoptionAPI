# 🐾 API de Adopción y Rescate Animal

[![CI - Build & Validate](https://github.com/TU_USUARIO/AnimalAdoptionAPI/actions/workflows/ci.yml/badge.svg)](https://github.com/TU_USUARIO/AnimalAdoptionAPI/actions/workflows/ci.yml)

> **Diplomado DevOps & Cloud Computing — Práctica 1**  
> Pipeline básico de Integración Continua con GitHub Actions para un proyecto .NET 8

---

## 📋 Descripción

Sistema web API desarrollado en **.NET 8** para la gestión de animales disponibles en un refugio. Permite listar, registrar y administrar mascotas para adopción, con un enfoque social orientado al rescate animal.

## 🏗️ Modelo de Datos

| Campo | Tipo | Descripción |
|---|---|---|
| `Id` | int | Identificador único |
| `Nombre` | string | Nombre del animal |
| `Especie` | string | Perro, Gato, Conejo, etc. |
| `Edad` | int | Edad en años |
| `EstadoDeSalud` | string | Excelente / Buena / En tratamiento |
| `Descripcion` | string | Descripción del animal |
| `Disponible` | bool | Si está disponible para adopción |
| `FechaIngreso` | DateTime | Fecha de ingreso al refugio |

## 🚀 Endpoints

| Método | Ruta | Descripción |
|---|---|---|
| `GET` | `/api/animales` | Lista todos los animales |
| `GET` | `/api/animales/disponibles` | Solo los disponibles para adopción |
| `GET` | `/api/animales/{id}` | Obtiene un animal por ID |
| `GET` | `/api/animales/especie/{especie}` | Filtra por especie |
| `POST` | `/api/animales` | Registra un nuevo animal |
| `PUT` | `/api/animales/{id}` | Actualiza datos de un animal |
| `DELETE` | `/api/animales/{id}` | Elimina un animal |
| `GET` | `/health` | Health check del servicio |

## ⚙️ Cómo ejecutar localmente

```bash
# 1. Clonar el repositorio
git clone https://github.com/TU_USUARIO/AnimalAdoptionAPI.git
cd AnimalAdoptionAPI

# 2. Restaurar dependencias
dotnet restore

# 3. Ejecutar la API
cd AnimalAdoptionAPI
dotnet run

# 4. Abrir Swagger UI en el navegador
# http://localhost:5000
```

## 🔄 Pipeline CI/CD

El archivo `.github/workflows/ci.yml` configura un pipeline automático que se ejecuta en cada `push` o `pull_request` a `main`:

```
Push a main
    │
    ▼
✅ Checkout código
    │
    ▼
⚙️  Setup .NET 8
    │
    ▼
📦 dotnet restore
    │
    ▼
🔨 dotnet build --configuration Release
    │
    ▼
📤 dotnet publish
    │
    ▼
📦 Upload artifact
    │
    ▼
📊 Reporte del pipeline
```

## 📁 Estructura del proyecto

```
AnimalAdoptionAPI/
├── .github/
│   └── workflows/
│       └── ci.yml              ← Pipeline de CI
├── AnimalAdoptionAPI/
│   ├── Controllers/
│   │   └── AnimalesController.cs
│   ├── Data/
│   │   └── AnimalStore.cs      ← Datos en memoria
│   ├── Models/
│   │   └── Animal.cs           ← Modelo de datos
│   ├── Program.cs              ← Configuración de la app
│   ├── appsettings.json
│   └── AnimalAdoptionAPI.csproj
├── AnimalAdoptionAPI.sln
├── .gitignore
└── README.md
```

## 📚 Tecnologías

- **.NET 8** — Framework principal
- **ASP.NET Core Web API** — Motor de la API REST
- **Swagger / OpenAPI** — Documentación interactiva
- **GitHub Actions** — Pipeline de CI/CD

---

*Práctica 1 — Diplomado DevOps & Cloud Computing*
