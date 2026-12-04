Aplicación móvil desarrollada con .NET MAUI y C# que permite administrar registros de personas mediante una interfaz sencilla e intuitiva. La aplicación utiliza SQLite para almacenar la información localmente y sigue el patrón de arquitectura MVVM para organizar el código y separar la lógica de presentación de la interfaz.

El proyecto incorpora funcionalidades del dispositivo móvil, como el acceso a la cámara, selección de fotografías desde la galería y obtención de la ubicación geográfica.

Tecnologías utilizadas

C#

.NET MAUI

XAML

SQLite

Arquitectura MVVM

Android

Funcionalidades principales

Gestión de personas

Registrar personas.

Consultar el listado de personas.

Editar información de los registros.

Validar los datos del formulario.

Almacenar la información localmente en SQLite.

Funciones del dispositivo

Fotografías

Tomar fotografías utilizando la cámara del dispositivo.

Seleccionar imágenes desde la galería.

Mostrar una vista previa de la fotografía.

Convertir las imágenes a formato Base64.

Guardar las fotografías junto con los datos de cada persona.

Mostrar las fotografías almacenadas en el listado.

Geolocalización

Solicitar permisos de ubicación.

Obtener la ubicación actual del dispositivo.

Registrar la latitud y longitud de cada persona.

Guardar las coordenadas en SQLite.

Abrir la ubicación registrada utilizando una aplicación de mapas.

Administración de permisos

Verificar los permisos disponibles.

Solicitar permisos en tiempo de ejecución.

Informar al usuario cuando un permiso sea denegado.

Manejar los errores relacionados con el acceso a las funciones del dispositivo.

Base de datos

El proyecto utiliza SQLite como sistema de almacenamiento local.

La información de las personas incluye los siguientes datos:

Información personal del registro.

Fotografía almacenada como cadena Base64.

Latitud de la ubicación.

Longitud de la ubicación.

Los datos permanecen almacenados localmente en el dispositivo.
<img width="1251" height="676" alt="image" src="https://github.com/user-attachments/assets/b660078d-ed27-499a-b19a-c936102cb95b" />
<img width="1149" height="226" alt="image" src="https://github.com/user-attachments/assets/0b227868-c462-41fd-9804-b028d4af6d76" />
<img width="1240" height="730" alt="image" src="https://github.com/user-attachments/assets/3d8ea717-83b1-4c4f-b255-9500f0afec94" />
<img width="376" height="217" alt="image" src="https://github.com/user-attachments/assets/0146df3e-c558-4620-a679-c6b134aca801" />

