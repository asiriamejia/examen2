Examen 2 - Aplicación Móvil .NET MAUI

Aplicación móvil multiplataforma desarrollada en *.NET MAUI* con consumo de servicios *API REST*, autenticación de usuarios y navegación entre vistas.

## Características principales
- *Inicio de sesión (LoginPage):* Validación de credenciales de usuario.
- *Listado general (ListadoPage):* Consulta y visualización de registros obtenidos desde el servicio API.
- *Vista de detalle (DetallePage):* Información específica de cada elemento seleccionado.
- *Perfil de usuario (PerfilPage):* Visualización de los datos del usuario autenticado.
- *Consumo de API (ApiService):* Comunicación HTTP y deserialización de datos en formato JSON.

## Tecnologías utilizadas
- *Framework:* .NET MAUI (C# / XAML)
- *IDE:* Visual Studio
- *Arquitectura:* Separación por Modelos, Servicios y Vistas

## Estructura del proyecto

text
examen2/
├── Properties/
├── Models/
│   └── Usuario.cs
├── Platforms/
│   ├── Android/
│   │   ├── Resources/
│   │   ├── AndroidManifest.xml
│   │   ├── MainActivity.cs
│   │   └── MainApplication.cs
│   ├── iOS/
│   ├── MacCatalyst/
│   ├── Tizen/
│   └── Windows/
├── Resources/
├── Services/
│   └── ApiService.cs
├── Views/
│   ├── DetallePage.xaml
│   ├── DetallePage.xaml.cs
│   ├── ListadoPage.xaml
│   ├── ListadoPage.xaml.cs
│   ├── LoginPage.xaml
│   ├── LoginPage.xaml.cs
│   ├── PerfilPage.xaml
│   └── PerfilPage.xaml.cs
├── App.xaml
├── App.xaml.cs
├── AppShell.xaml
├── AppShell.xaml.cs
├── Informe_examen2.pdf
├── MainPage.xaml
└── MauiProgram.cs
