using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructrure.Persistence.EntityConfiguration
{
    internal class ServiceBlueprintConfiguration : IEntityTypeConfiguration<ServiceBlueprint>
    {
        public void Configure(EntityTypeBuilder<ServiceBlueprint> entity)
        {
            entity.HasData(
                // Tareas de "Catering Premium Boda" (1)
                new ServiceBlueprint
                {
                    Id = 1,
                    Name = "Confirmar menú con el cliente",
                    Description = "Llamar al cliente para confirmar el menú seleccionado para el evento.",
                    DaysBeforeEvent = 60,
                    AssociatedServiceId = 1
                },
                new ServiceBlueprint
                {
                    Id = 2,
                    Name = "Elegir proveedor",
                    Description = "Seleccionar una empresa para subcontratar el catering.",
                    DaysBeforeEvent = 50,
                    AssociatedServiceId = 1
                },
                new ServiceBlueprint
                {
                    Id = 3,
                    Name = "Contar empleados",
                    Description = "Definir la cantidad de empleados que atenderán a los invitados",
                    DaysBeforeEvent = 30,
                    AssociatedServiceId = 1
                },

                // Tareas de "Catering Corporativo" (2)
                new ServiceBlueprint
                {
                    Id = 4,
                    Name = "Confirmar menú con el cliente",
                    Description = "Llamar al cliente para confirmar el menú seleccionado para el evento.",
                    DaysBeforeEvent = 21,
                    AssociatedServiceId = 2
                },
                new ServiceBlueprint
                {
                    Id = 5,
                    Name = "Elegir proveedor",
                    Description = "Seleccionar una empresa para subcontratar el catering.",
                    DaysBeforeEvent = 21,
                    AssociatedServiceId = 2
                },
                new ServiceBlueprint
                {
                    Id = 6,
                    Name = "Contar empleados",
                    Description = "Definir la cantidad de empleados que atenderán a los invitados",
                    DaysBeforeEvent = 15,
                    AssociatedServiceId = 1
                },

                // Tareas de "Catering Infantil Temático" (3)
                new ServiceBlueprint
                {
                    Id = 7,
                    Name = "Confirmar menú con el cliente",
                    Description = "Llamar al cliente para confirmar el menú seleccionado para el evento.",
                    DaysBeforeEvent = 20,
                    AssociatedServiceId = 3
                },
                new ServiceBlueprint
                {
                    Id = 8,
                    Name = "Elegir proveedor",
                    Description = "Seleccionar una empresa para subcontratar el catering.",
                    DaysBeforeEvent = 15,
                    AssociatedServiceId = 3
                },

                // Tareas de "Fotografía Boda Premium" (4)
                new ServiceBlueprint
                {
                    Id = 9,
                    Name = "Tamaño de album",
                    Description = "Confirmar al fotógrafo el tamaño de las fotos del album.",
                    DaysBeforeEvent = 7,
                    AssociatedServiceId = 4
                },

                // Tareas de "Video Boda" (5)
                new ServiceBlueprint
                {
                    Id = 10,
                    Name = "Enviar fotos",
                    Description = "Enviarle las fotos al editor para que prepare el video.",
                    DaysBeforeEvent = 21,
                    AssociatedServiceId = 5
                },
                new ServiceBlueprint
                {
                    Id = 11,
                    Name = "Duración del video",
                    Description = "Elegir la duración del video.",
                    DaysBeforeEvent = 14,
                    AssociatedServiceId = 5
                },

                // Tareas de "Fotografía Eventos Corporativos" (6)
                new ServiceBlueprint
                {
                    Id = 12,
                    Name = "Confirmar tipo de fotografías",
                    Description = "Llamar al cliente para confirmar si se requieren fotografías de producto, potencias, networking y/o grupales.",
                    DaysBeforeEvent = 14,
                    AssociatedServiceId = 6
                },
                new ServiceBlueprint
                {
                    Id = 13,
                    Name = "Definir Cobertura",
                    Description = "Definir el tipo de cobertura (formal, documental, artistica, etc.).",
                    DaysBeforeEvent = 7,
                    AssociatedServiceId = 6
                },
                new ServiceBlueprint
                {
                    Id = 14,
                    Name = "Definir horario",
                    Description = "Añadir en el timeline un horario de cobertura (inicio y fin).",
                    DaysBeforeEvent = 14,
                    AssociatedServiceId = 6
                },

                // Tareas de "Fotografía Cumpleaños" (7)
                new ServiceBlueprint
                {
                    Id = 15,
                    Name = "Confirmar locación y condiciones de luz",
                    Description = "Verificar el espacio del cumpleaños para conocer condiciones de iluminación y puntos estratégicos para fotografías naturales y grupales.",
                    DaysBeforeEvent = 5,
                    AssociatedServiceId = 7
                },
                new ServiceBlueprint
                {
                    Id = 16,
                    Name = "Coordinar ingreso y horario del fotógrafo",
                    Description = "Confirmar con el fotógrafo la hora exacta de llegada, acceso al lugar y tiempo estimado de cobertura.",
                    DaysBeforeEvent = 3,
                    AssociatedServiceId = 7
                },
                new ServiceBlueprint
                {
                    Id = 17,
                    Name = "Definir lista de momentos clave a capturar",
                    Description = "Elaborar junto al cliente una lista de fotos imprescindibles como soplado de velas, juegos y fotos familiares.",
                    DaysBeforeEvent = 2,
                    AssociatedServiceId = 7
                },

                // Tareas de "Decoración Boda Luxury" (8)
                new ServiceBlueprint
                {
                    Id = 18,
                    Name = "Revisión técnica del salón con decorador",
                    Description = "Coordinar visita al lugar del evento para definir distribución, puntos de iluminación y alturas de estructuras decorativas.",
                    DaysBeforeEvent = 15,
                    AssociatedServiceId = 8
                },
                new ServiceBlueprint
                {
                    Id = 19,
                    Name = "Confirmar entregas y montaje de proveedores",
                    Description = "Coordinar horarios de llegada de flores, mobiliario, luces y texturas para montaje sincronizado sin interferir con otros servicios.",
                    DaysBeforeEvent = 3,
                    AssociatedServiceId = 8
                },
                new ServiceBlueprint
                {
                    Id = 20,
                    Name = "Verificar plan de desmontaje post evento",
                    Description = "Asegurar tiempos y responsables del retiro de decoración sin afectar el cierre del salón o penalizaciones.",
                    DaysBeforeEvent = 1,
                    AssociatedServiceId = 8
                },

                // Tareas de "Decoración Corporativa" (9)
                new ServiceBlueprint
                {
                    Id = 21,
                    Name = "Definir esquema de montaje según plano del evento",
                    Description = "Establecer zonas de ambientación y puntos de marca según layout aprobado del evento corporativo.",
                    DaysBeforeEvent = 7,
                    AssociatedServiceId = 9
                },
                new ServiceBlueprint
                {
                    Id = 22,
                    Name = "Coordinar entrega de materiales corporativos",
                    Description = "Gestionar el ingreso y almacenamiento de materiales de marca, banners o estructuras promocionales antes del montaje.",
                    DaysBeforeEvent = 5,
                    AssociatedServiceId = 9
                },
                new ServiceBlueprint
                {
                    Id = 23,
                    Name = "Supervisar montaje para cumplir lineamientos de marca",
                    Description = "Verificar que colores, proporciones y ubicaciones respeten la identidad visual corporativa y estándares del cliente.",
                    DaysBeforeEvent = 1,
                    AssociatedServiceId = 9
                },

                // Tareas de "Decoración Temática Infantil" (10)
                new ServiceBlueprint
                {
                    Id = 24,
                    Name = "Definir concepto y paleta temática",
                    Description = "Seleccionar junto al cliente los elementos decorativos, colores y personajes para garantizar coherencia visual del tema infantil.",
                    DaysBeforeEvent = 10,
                    AssociatedServiceId = 10
                },
                new ServiceBlueprint
                {
                    Id = 25,
                    Name = "Verificar espacio y puntos de instalación",
                    Description = "Revisar el lugar del evento para planificar ubicación de fondos, globos y zonas de juegos o dulces.",
                    DaysBeforeEvent = 5,
                    AssociatedServiceId = 10
                },
                new ServiceBlueprint
                {
                    Id = 26,
                    Name = "Controlar armado de decoración el día del evento",
                    Description = "Supervisar que el montaje siga el diseño aprobado, asegurando seguridad y estabilidad de estructuras.",
                    DaysBeforeEvent = 0,
                    AssociatedServiceId = 10
                }
            );
        }
    }
}
