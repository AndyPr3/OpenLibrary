# 📚 OpenLibrary API

Backend desarrollado en **.NET 8** usando **Clean Architecture**.

---

## 🧱 Arquitectura

- **OpenLibrary.Api** → API REST, Controllers, Swagger, Middleware
- **OpenLibrary.Application** → Casos de uso, DTOs, Interfaces
- **OpenLibrary.Domain** → Entidades y reglas de dominio
- **OpenLibrary.Infrastructure** → EF Core, SQLite InMemory, Seguridad, SOAP/REST externos
- **OpenLibrary.UnitTests** → Tests unitarios
- **OpenLibrary.IntegrationTests** → Tests de integración (API real)

Arquitectura basada en **Clean Architecture**.


## ⚙️ Requisitos

- .NET SDK **8.0**
- Visual Studio **2022** (Community o superior) o Visual Studio Code
- Docker (opcional, para contenedores)

## 🛠️ Build de la imagen Docker

docker build -t openlibrary:latest .  

## ▶️ Ejecutar el contenedor
docker run -p 8080:8080 openlibrary:latest

## ▶️ Acceder a Swagger
http://localhost:8080/swagger

### 🔐 Credenciales por defecto
Usuario: admin  
Password: Admin123
