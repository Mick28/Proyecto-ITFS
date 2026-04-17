# 🎓 Sistema de Gestión – Instituto Terciario

![.NET](https://img.shields.io/badge/.NET-8-blue)
![CSharp](https://img.shields.io/badge/C%23-Programming-green)
![Arquitectura](https://img.shields.io/badge/Arquitectura-Capas-orange)
![Persistencia](https://img.shields.io/badge/Persistencia-JSON-yellow)
![Estado](https://img.shields.io/badge/Estado-Académico-lightgrey)

---

## 📌 Descripción

Sistema desarrollado para la gestión integral de un instituto terciario, permitiendo administrar:

* Inscripción de alumnos
* Asignación de cursos
* Control de pagos
* Registro de asistencia
* Emisión de certificados

El proyecto aplica conceptos de **Programación Orientada a Objetos (POO)**, **UML** y **arquitectura en capas**, reemplazando base de datos tradicional por persistencia en **archivos JSON**.

---

## 🎯 Objetivos del Sistema

✔ Digitalizar el proceso de inscripción
✔ Automatizar validaciones de negocio
✔ Centralizar la información académica
✔ Facilitar la gestión administrativa

---

## 🏗️ Arquitectura

El sistema está organizado en capas bien definidas:

```id="1x6l1k"
InstitutoTerciario/
│
├── Data/          → Persistencia JSON
├── Models/        → Entidades del dominio
├── Services/      → Lógica de negocio
├── UI/            → Interfaz de usuario (consola)
└── DataStore/     → Archivo JSON real
```

Flujo:

```id="1c3r9s"
UI → Services → Data → JSON
```

---

## 💾 Persistencia (JSON)

El sistema guarda toda la información en:

```id="q7a4m1"
/DataStore/instituto_terciario.json
```

📌 Características:

* Serialización con `System.Text.Json`
* Sin base de datos externa
* Persistencia simple y portable
* Ideal para entorno académico

---

## 🧱 Modelo del Sistema (Resumen UML)

| Entidad     | Función                          |
| ----------- | -------------------------------- |
| Postulante  | Persona que solicita inscripción |
| Alumno      | Postulante registrado con legajo |
| Curso       | Unidad académica                 |
| Docente     | Responsable del curso            |
| Inscripción | Relación alumno-curso            |
| Pago        | Registro de abono                |
| ListaEspera | Gestión de cupo completo         |
| Asistencia  | Registro de presencia            |
| Certificado | Resultado final del curso        |

---

## ⚙️ Reglas de Negocio

* El postulante pasa a ser alumno al registrarse
* Se genera un **legajo único**
* Los cursos tienen **cupo limitado**
* Lista de espera es **opcional**
* Modalidades de pago:

| Método           | Condición        |
| ---------------- | ---------------- |
| Efectivo         | 25% descuento    |
| Tarjeta 1 pago   | Sin modificación |
| Tarjeta 3 cuotas | +10% recargo     |

* Certificado:

  * ≥ 80% asistencia
  * Examen aprobado

---

## 🧪 Testing

Se contemplan:

* ✔ Pruebas unitarias
* ✔ Pruebas funcionales
* ✔ Pruebas de usuario (UAT)

Casos clave:

* Validación de DNI duplicado
* Control de cupo
* Cálculo de pagos
* Emisión de certificados

---

## 🚀 Instalación y Ejecución

### 🔧 Requisitos

* [.NET 8 SDK](https://dotnet.microsoft.com/)

---

### ▶️ Ejecutar proyecto

```bash id="l3d9e1"
dotnet build
dotnet run
```

---

### 📦 Generar ejecutable

```bash id="x7t2m8"
dotnet publish -c Release -r win-x64 --self-contained true -o ./publish
```

---

## 👥 Roles del Sistema

| Rol           | Permisos               |
| ------------- | ---------------------- |
| Administrador | Acceso total           |
| Secretaría    | Inscripciones y pagos  |
| Docente       | Registro de asistencia |
| Consulta      | Solo lectura           |

---

## 🧠 Tecnologías

* C# (.NET 8)
* Programación Orientada a Objetos
* JSON (persistencia)
* Arquitectura en capas

---

## 📊 Metodología

El proyecto se desarrolló en fases:

1. Análisis preliminar
2. Análisis funcional
3. Diseño orgánico
4. Modelado de datos
5. Implementación
6. Testing
7. Deploy

---

## 📚 Enfoque Académico

Este proyecto demuestra:

* Modelado UML aplicado
* Separación de responsabilidades
* Implementación sin base de datos
* Adaptación de arquitectura a requisitos

---

## 📝 Conclusión

El sistema logra resolver el flujo completo de inscripción en un instituto terciario de manera estructurada, modular y escalable a nivel conceptual.

La utilización de JSON como persistencia permite simplificar la implementación sin perder claridad en la lógica del negocio.

---

## 👨‍💻 Autores

* Miguel Ángel Escurra
* Carolina Inés Fuentes
* Micaela Salinas
* Sai Sanchez
* Cristian Rodas

---

## 🎓 Información Académica

* Materia: Desarrollo de Sistemas Orientado a Objetos
* Comisión: 1º D – Grupo 5
* Profesora: Silvia Cañizares
* Año: 2026

---

## ⭐ Recomendación

Si estás viendo este proyecto como referencia:

👉 Usalo como base para evolucionar hacia:

* API REST
* Base de datos real (SQL)
* Frontend web

---
