# 

# \# Diamond - Sistema de Gestión para Cafetería

# 

# \## 1. Descripción del software

# 

# Diamond es un sistema de gestión desarrollado para una cafetería, con la finalidad de mejorar la administración de productos, inventario, pedidos, cocina, ventas, usuarios y reportes.

# 

# El sistema permite registrar y almacenar la información de manera centralizada en una base de datos MySQL alojada en la nube. Esto permite que diferentes dispositivos puedan consultar y actualizar la información del negocio.

# 

# La aplicación es multiplataforma y cuenta con versiones para Windows y Android.

# 

# \## 2. Integrantes

# 

# | Nombre | Participación |

# |---|---|

# | Miguel Abraham Martinez Ruz | Desarrollo, diseño, pruebas, documentación y control de versiones |

# 

# \*\*Modalidad:\*\* Trabajo individual.

# 

# \## 3. Objetivo general

# 

# Desarrollar un sistema multiplataforma que permita automatizar y mejorar los procesos administrativos y operativos de una cafetería, reduciendo los errores en el registro de pedidos, ventas y control de inventario.

# 

# \## 4. Objetivos específicos

# 

# \- Automatizar el registro y almacenamiento de pedidos.

# \- Administrar los productos e insumos de la cafetería.

# \- Controlar las existencias del inventario.

# \- Descontar automáticamente los insumos utilizados en la preparación de pedidos.

# \- Registrar las ventas y diferentes métodos de pago.

# \- Administrar usuarios mediante roles y permisos.

# \- Generar reportes administrativos con gráficas y archivos PDF.

# \- Mantener la información sincronizada entre diferentes dispositivos.

# \- Implementar un control de versiones organizado mediante Git y GitHub.

# 

# \## 5. Tecnologías utilizadas

# 

# | Tecnología | Función |

# |---|---|

# | C# | Lenguaje de programación |

# | .NET 10 | Plataforma de desarrollo |

# | .NET MAUI | Desarrollo de la aplicación multiplataforma |

# | ASP.NET Core Web API | Desarrollo de la API REST |

# | Entity Framework Core | Acceso y administración de datos |

# | MySQL | Base de datos relacional |

# | Aiven | Alojamiento de la base de datos en la nube |

# | Render | Alojamiento de la API |

# | JWT | Autenticación y autorización |

# | Syncfusion | Generación de gráficas |

# | QuestPDF | Generación de reportes PDF |

# | Visual Studio | Entorno de desarrollo |

# | Git | Sistema de control de versiones |

# | GitHub | Alojamiento del repositorio |

# 

# \## 6. Arquitectura del sistema

# 

# Diamond utiliza una arquitectura cliente-servidor que permite separar la interfaz de usuario, la lógica del negocio y el almacenamiento de información.

# 

# ```mermaid

# flowchart TD

# &#x20;   A\[Aplicación Windows] --> C\[API REST ASP.NET Core]

# &#x20;   B\[Aplicación Android] --> C

# &#x20;   C --> D\[Entity Framework Core]

# &#x20;   D --> E\[MySQL en Aiven]

# ```

# 

# La aplicación desarrollada con .NET MAUI realiza solicitudes HTTP a la API alojada en Render. La API procesa las solicitudes, realiza las validaciones correspondientes y se comunica con la base de datos MySQL.

# 

# Esta arquitectura permite mantener la información centralizada y evita que cada dispositivo dependa de una base de datos independiente.

# 

# \## 7. Módulos del sistema

# 

# \### Productos

# 

# \- Registro de productos.

# \- Consulta y búsqueda de productos.

# \- Modificación de información.

# \- Administración de precios y categorías.

# \- Desactivación de productos.

# \- Registro de instrucciones de preparación.

# 

# \### Inventario

# 

# \- Registro y administración de insumos.

# \- Control de existencias.

# \- Registro de entradas de inventario.

# \- Configuración de unidades de medida.

# \- Alertas de existencias bajas.

# 

# \### Recetas

# 

# \- Asociación de productos con insumos.

# \- Registro de cantidades necesarias.

# \- Modificación de recetas.

# \- Cálculo de insumos utilizados en cada pedido.

# 

# \### Pedidos

# 

# \- Registro automático de pedidos.

# \- Selección de productos y cantidades.

# \- Registro de datos del cliente.

# \- Consulta de pedidos.

# \- Envío de pedidos al área de cocina.

# \- Control de estados del pedido.

# 

# \### Cocina

# 

# \- Consulta de pedidos pendientes de preparación.

# \- Visualización de recetas e instrucciones.

# \- Consulta de cantidades de insumos necesarios.

# \- Finalización de pedidos.

# \- Descuento automático de inventario.

# \- Protección contra descuentos duplicados.

# 

# \### Ventas

# 

# \- Registro de ventas.

# \- Métodos de pago en efectivo, tarjeta y transferencia.

# \- Cálculo del cambio.

# \- Consulta del historial de ventas.

# \- Protección contra registros duplicados.

# 

# \### Usuarios

# 

# \- Inicio de sesión.

# \- Registro y administración de usuarios.

# \- Asignación de roles y permisos.

# \- Restablecimiento de contraseñas.

# \- Activación y desactivación de usuarios.

# 

# Los roles disponibles son:

# 

# \- Administrador.

# \- Mesero.

# \- Cocinero.

# \- Cajero.

# 

# \### Auditoría

# 

# \- Identificación del empleado que registra un pedido.

# \- Identificación del empleado que prepara un pedido.

# \- Identificación del empleado que realiza una venta.

# \- Consulta de actividad de los empleados.

# 

# \### Reportes

# 

# \- Consulta de ingresos.

# \- Total de ventas y pedidos.

# \- Productos más vendidos.

# \- Métodos de pago utilizados.

# \- Actividad de los empleados.

# \- Alertas de inventario.

# \- Visualización de gráficas.

# \- Generación y exportación de reportes PDF.

# 

# \## 8. Flujo de funcionamiento

# 

# ```mermaid

# flowchart TD

# &#x20;   A\[Registrar pedido] --> B\[Guardar en MySQL]

# &#x20;   B --> C\[Enviar a cocina]

# &#x20;   C --> D\[Preparar pedido]

# &#x20;   D --> E\[Marcar pedido realizado]

# &#x20;   E --> F\[Descontar insumos]

# &#x20;   F --> G\[Registrar venta]

# &#x20;   G --> H\[Actualizar reportes]

# ```

# 

# El pedido se almacena desde el momento en que es registrado. Posteriormente, se envía al área de cocina para su preparación.

# 

# Cuando el pedido se marca como realizado, el sistema descuenta automáticamente los insumos correspondientes. Finalmente, se registra la venta y la información queda disponible para los reportes administrativos.

# 

# \## 9. Control de versiones

# 

# Para el desarrollo del proyecto Diamond se utilizaron Git y GitHub, implementando un flujo de trabajo basado en GitFlow.

# 

# El uso del control de versiones permitió registrar los cambios realizados durante el desarrollo, mantener un historial de las funcionalidades implementadas y organizar el proyecto mediante diferentes ramas.

# 

# \## 10. Estructura de ramas

# 

# Durante el desarrollo se utilizaron 13 ramas:

# 

# | Rama | Función |

# |---|---|

# | master | Mantener la versión estable del sistema |

# | develop | Integrar las funcionalidades desarrolladas |

# | feature/productos | Desarrollo del módulo de productos |

# | feature/inventario | Desarrollo del módulo de inventario |

# | feature/recetas | Desarrollo del módulo de recetas |

# | feature/pedidos | Desarrollo del módulo de pedidos |

# | feature/cocina | Desarrollo del módulo de cocina |

# | feature/ventas | Desarrollo del módulo de ventas |

# | feature/usuarios | Desarrollo de autenticación y usuarios |

# | feature/auditoria | Desarrollo de auditoría de empleados |

# | feature/reportes | Desarrollo de reportes administrativos |

# | feature/despliegue | Configuración del despliegue en Render |

# | feature/instaladores | Preparación de instaladores |

# 

# \## 11. Justificación del uso de GitFlow

# 

# Se decidió utilizar GitFlow porque el sistema Diamond cuenta con diferentes módulos que requieren ser desarrollados, probados e integrados de manera organizada.

# 

# Aunque el proyecto fue realizado individualmente, el uso de ramas permitió separar las funcionalidades y mantener un mayor control sobre los cambios realizados.

# 

# La rama master se utilizó para mantener la versión estable del sistema, mientras que develop se utilizó como rama de integración. Las ramas feature permitieron trabajar en funcionalidades específicas.

# 

# Se implementó una versión adaptada de GitFlow, debido a que no fue necesario utilizar ramas release ni hotfix durante el desarrollo.

# 

# \### Comparación con otros flujos de trabajo

# 

# | Flujo de trabajo | Características | Motivo de elección o descarte |

# |---|---|---|

# | GitFlow | Utiliza ramas principales, de desarrollo y de funcionalidades | Fue seleccionado porque permite organizar el desarrollo por módulos y separar la versión estable |

# | GitHub Flow | Utiliza una rama principal y ramas temporales | Es más sencillo, pero no contempla una rama de integración permanente |

# | GitLab Flow | Integra ramas de desarrollo con ambientes de despliegue | Su estructura adicional no fue necesaria para este proyecto |

# | Trunk-Based Development | Integra cambios frecuentes en una rama principal | Requiere una integración continua más frecuente y ofrece una separación menos prolongada de funcionalidades |

# 

# GitFlow no es necesariamente superior a los demás flujos de trabajo. Sin embargo, para las características y objetivos académicos de Diamond, su estructura permitió mantener una organización clara durante el desarrollo.

# 

# \### Flujo de trabajo utilizado

# 

# ```mermaid

# flowchart LR

# &#x20;   A\[master] --> B\[develop]

# &#x20;   B --> C\[feature/modulo]

# &#x20;   C --> D\[Desarrollo y pruebas]

# &#x20;   D --> E\[Integracion en develop]

# &#x20;   E --> F\[Actualizacion de master]

# ```

# 

# Durante el desarrollo se utilizaron principalmente fusiones fast-forward, debido a que las funcionalidades fueron implementadas de manera secuencial.

# 

# \## 12. Comandos de Git utilizados

# 

# | Comando | Función |

# |---|---|

# | git clone | Clonar un repositorio |

# | git status | Consultar el estado del repositorio |

# | git add | Agregar cambios al área de preparación |

# | git commit | Registrar cambios |

# | git branch | Consultar y administrar ramas |

# | git switch | Cambiar o crear ramas |

# | git merge | Integrar cambios entre ramas |

# | git push | Enviar cambios a GitHub |

# | git pull | Obtener e integrar cambios remotos |

# | git log | Consultar el historial de commits |

# | git remote -v | Consultar las conexiones remotas |

# | git bundle | Crear un respaldo del repositorio |

# | git filter-repo | Sanear el historial del repositorio |

# | git fsck | Verificar la integridad del repositorio |

# 

# \## 13. Estructura del proyecto

# 

# ```text

# Diamond/

# ├── Diamond/

# │   ├── Models/

# │   ├── Pages/

# │   ├── Services/

# │   ├── Platforms/

# │   └── Resources/

# ├── Diamond.API/

# │   ├── Controllers/

# │   ├── Models/

# │   ├── Data/

# │   ├── Migrations/

# │   └── Services/

# ├── Diamond.slnx

# ├── .gitignore

# ├── .gitattributes

# └── README.md

# ```

# 

# \## 14. Requisitos para el desarrollo

# 

# \- Visual Studio compatible con .NET 10.

# \- SDK de .NET 10.

# \- Carga de trabajo de desarrollo multiplataforma .NET MAUI.

# \- Herramientas de desarrollo ASP.NET.

# \- Git.

# \- Una instancia de MySQL.

# \- Conexión a Internet.

# 

# \## 15. Instalación y ejecución

# 

# \### Clonar el repositorio

# 

# ```bash

# git clone https://github.com/MiguelAbrham/Diamond.git

# cd Diamond

# ```

# 

# \### Abrir el proyecto

# 

# 1\. Abrir Visual Studio.

# 2\. Seleccionar el archivo Diamond.slnx.

# 3\. Restaurar los paquetes NuGet.

# 4\. Configurar las variables de entorno o secretos de usuario.

# 5\. Compilar la solución.

# 6\. Ejecutar la API y configurar la dirección correspondiente en la aplicación cliente.

# 7\. Seleccionar Windows o Android como plataforma de ejecución.

# 

# Para utilizar una instancia propia de la API es necesario configurar una base de datos MySQL, aplicar las migraciones correspondientes y configurar la autenticación JWT.

# 

# \## 16. Despliegue

# 

# La API de Diamond se encuentra alojada en Render y utiliza una base de datos MySQL alojada en Aiven.

# 

# Se generaron instaladores para las siguientes plataformas:

# 

# \- Windows: paquete MSIX.

# \- Android: paquete APK.

# 

# El instalador de Windows utiliza un certificado de firma propio, por lo que puede requerir instalar previamente el certificado público de confianza.

# 

# La aplicación requiere conexión a Internet para comunicarse con la API. Debido al uso de un servicio de alojamiento gratuito, la primera solicitud puede presentar un tiempo de espera adicional.

# 

# \## 17. Seguridad

# 

# El sistema implementa diferentes mecanismos de seguridad:

# 

# \- Autenticación mediante JWT.

# \- Almacenamiento de contraseñas mediante hash.

# \- Autorización mediante roles.

# \- Validación de solicitudes.

# \- Limitación de intentos de inicio de sesión.

# \- Revocación de tokens ante determinados cambios de usuario.

# \- Protección contra ventas duplicadas.

# \- Control de concurrencia en operaciones de inventario.

# \- Uso de variables de entorno y secretos de usuario.

# \- Comunicación con la API mediante HTTPS.

# 

# Antes de la publicación del repositorio se realizó un respaldo y un saneamiento del historial de Git para eliminar archivos de pruebas que podían contener información sensible.

# 

# También se actualizaron las credenciales correspondientes y se verificó la integridad del repositorio.

# 

# Por motivos de seguridad, no se incluyen contraseñas, claves JWT, cadenas de conexión reales ni certificados privados dentro de esta documentación.

# 

# \## 18. Pruebas realizadas

# 

# Durante el desarrollo se realizaron pruebas de:

# 

# \- Registro y consulta de productos.

# \- Administración de inventario.

# \- Registro y modificación de recetas.

# \- Registro y preparación de pedidos.

# \- Descuento automático de insumos.

# \- Registro de ventas.

# \- Autenticación y autorización.

# \- Administración de usuarios.

# \- Generación de reportes PDF.

# \- Sincronización entre dispositivos.

# \- Instalación en Windows y Android.

# \- Compilación y despliegue de la API.

# 

# \## 19. Estado del proyecto

# 

# El sistema cuenta con sus módulos principales implementados y probados en Windows y Android.

# 

# La API y la base de datos se encuentran alojadas en la nube, permitiendo la comunicación y sincronización de información entre dispositivos.

# 

# \## 20. Conclusión

# 

# El desarrollo de Diamond permitió aplicar conocimientos de programación, bases de datos, desarrollo multiplataforma, servicios web, seguridad y control de versiones.

# 

# La implementación de GitFlow facilitó la organización del proyecto mediante ramas específicas para cada funcionalidad, manteniendo un historial de los cambios realizados durante el desarrollo.

# 

# Como resultado, se obtuvo un sistema que permite mejorar la administración de una cafetería mediante la automatización de sus principales procesos.

# 

# \---

# 

# \*\*Desarrollado por:\*\* Miguel Abraham Martinez Ruz

# 

# \*\*Proyecto académico individual - 2026\*\*



