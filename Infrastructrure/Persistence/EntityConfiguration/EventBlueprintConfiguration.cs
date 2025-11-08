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
    internal class EventBlueprintConfiguration : IEntityTypeConfiguration<EventBlueprint>
    {
        public void Configure(EntityTypeBuilder<EventBlueprint> entity)
        {
            entity.HasData(
                // Tareas de "Boda" (1)
                new EventBlueprint
                {
                    Id = 27,
                    Name = "Confirmar itinerario completo del día",
                    Description = "Coordinar con los novios, proveedor del salón y transporte el cronograma desde la ceremonia hasta el cierre de la fiesta.",
                    DaysBeforeEvent = 7,
                    AssociatedTypeId = 1
                },
                new EventBlueprint
                {
                    Id = 28,
                    Name = "Supervisar montaje general",
                    Description = "Verificar instalación de decoración, sonido, iluminación y mesas según el diseño aprobado.",
                    DaysBeforeEvent = 1,
                    AssociatedTypeId = 1
                },
                new EventBlueprint
                {
                    Id = 29,
                    Name = "Coordinar llegada de proveedores críticos",
                    Description = "Confirmar horarios de arribo de catering, música y fotógrafo para evitar solapamientos.",
                    DaysBeforeEvent = 2,
                    AssociatedTypeId = 1
                },

                // Tareas de "Cumpleaños Infantil" (2)
                new EventBlueprint
                {
                    Id = 30,
                    Name = "Confirmar animadores y horarios de juegos",
                    Description = "Establecer con el equipo de animación la secuencia de actividades y horarios de inicio.",
                    DaysBeforeEvent = 3,
                    AssociatedTypeId = 2
                },
                new EventBlueprint
                {
                    Id = 31,
                    Name = "Verificar montaje de zona infantil segura",
                    Description = "Controlar que el área de juegos y mesas esté protegida y libre de riesgos.",
                    DaysBeforeEvent = 1,
                    AssociatedTypeId = 2
                },
                new EventBlueprint
                {
                    Id = 32,
                    Name = "Revisar entrega de torta y dulces",
                    Description = "Confirmar llegada puntual de la torta, dulcería y refrigerios antes del evento.",
                    DaysBeforeEvent = 0,
                    AssociatedTypeId = 2
                },

                // Tareas de "Conferencia" (3)
                new EventBlueprint
                {
                    Id = 33,
                    Name = "Verificar equipos audiovisuales y conexión",
                    Description = "Comprobar proyectores, micrófonos y conexión a internet para ponentes.",
                    DaysBeforeEvent = 2,
                    AssociatedTypeId = 3
                },
                new EventBlueprint
                {
                    Id = 34,
                    Name = "Coordinar acreditaciones y registro",
                    Description = "Asegurar que el proceso de ingreso y acreditación sea fluido y esté señalizado.",
                    DaysBeforeEvent = 1,
                    AssociatedTypeId = 3
                },
                new EventBlueprint
                {
                    Id = 35,
                    Name = "Confirmar tiempos de ponencias y breaks",
                    Description = "Sincronizar horarios con moderadores, coffee breaks y paneles de discusión.",
                    DaysBeforeEvent = 1,
                    AssociatedTypeId = 3
                },

                // Tareas de "XV Años" (4)
                new EventBlueprint
                {
                    Id = 36,
                    Name = "Confirmar ensayo general del vals",
                    Description = "Verificar que todos los participantes del vals conozcan el orden y los tiempos.",
                    DaysBeforeEvent = 3,
                    AssociatedTypeId = 4
                },
                new EventBlueprint
                {
                    Id = 37,
                    Name = "Revisar vestuario y accesorios",
                    Description = "Comprobar disponibilidad del vestido principal y los cambios de ropa planificados.",
                    DaysBeforeEvent = 5,
                    AssociatedTypeId = 4
                },
                new EventBlueprint
                {
                    Id = 38,
                    Name = "Supervisar decoración y entrada de la quinceañera",
                    Description = "Asegurar que la decoración esté lista y coordinada con el momento de ingreso.",
                    DaysBeforeEvent = 0,
                    AssociatedTypeId = 4
                },

                // Tareas de "Bautizo/Primera Comunión" (5)
                new EventBlueprint
                {
                    Id = 39,
                    Name = "Confirmar hora y lugar de la ceremonia religiosa",
                    Description = "Verificar con la iglesia los horarios y requisitos litúrgicos del evento.",
                    DaysBeforeEvent = 7,
                    AssociatedTypeId = 5
                },
                new EventBlueprint
                {
                    Id = 40,
                    Name = "Coordinar traslado al salón de recepción",
                    Description = "Garantizar que el transporte esté disponible al finalizar la ceremonia.",
                    DaysBeforeEvent = 2,
                    AssociatedTypeId = 5
                },
                new EventBlueprint
                {
                    Id = 41,
                    Name = "Verificar mesa principal y recuerdos",
                    Description = "Comprobar que los souvenirs, decoración y pastel estén listos antes de la llegada de invitados.",
                    DaysBeforeEvent = 0,
                    AssociatedTypeId = 5
                },

                // Tareas de "Aniversario Corporativo" (6)
                new EventBlueprint
                {
                    Id = 42,
                    Name = "Definir programa oficial y orden de discursos",
                    Description = "Acordar con dirección los oradores, tiempos y secuencia de presentaciones.",
                    DaysBeforeEvent = 5,
                    AssociatedTypeId = 6
                },
                new EventBlueprint
                {
                    Id = 43,
                    Name = "Verificar montaje de marca y señalética",
                    Description = "Asegurar que los logos y banners institucionales estén correctamente ubicados.",
                    DaysBeforeEvent = 2,
                    AssociatedTypeId = 6
                },
                new EventBlueprint
                {
                    Id = 44,
                    Name = "Coordinar registro fotográfico y de prensa",
                    Description = "Garantizar cobertura audiovisual y comunicación con medios invitados.",
                    DaysBeforeEvent = 1,
                    AssociatedTypeId = 6
                },

                // Tareas de "Graduación" (7)
                new EventBlueprint
                {
                    Id = 45,
                    Name = "Coordinar ensayos con alumnos y presentadores",
                    Description = "Organizar prueba general de protocolo y orden de entrega de diplomas.",
                    DaysBeforeEvent = 3,
                    AssociatedTypeId = 7
                },
                new EventBlueprint
                {
                    Id = 46,
                    Name = "Verificar sistema de sonido y proyección de nombres",
                    Description = "Asegurar funcionamiento del audio y presentación visual de graduados.",
                    DaysBeforeEvent = 1,
                    AssociatedTypeId = 7
                },
                new EventBlueprint
                {
                    Id = 47,
                    Name = "Controlar tiempos del evento y salida de egresados",
                    Description = "Supervisar que los bloques se cumplan y la ceremonia fluya sin retrasos.",
                    DaysBeforeEvent = 0,
                    AssociatedTypeId = 7
                },

                // Tareas de "Baby Shower" (8)
                new EventBlueprint
                {
                    Id = 48,
                    Name = "Definir dinámica de juegos y regalos",
                    Description = "Acordar con el organizador las actividades y tiempos de cada juego.",
                    DaysBeforeEvent = 3,
                    AssociatedTypeId = 8
                },
                new EventBlueprint
                {
                    Id = 49,
                    Name = "Confirmar entrega del candy bar y souvenirs",
                    Description = "Asegurar llegada de dulces y recuerdos decorativos según el tema elegido.",
                    DaysBeforeEvent = 1,
                    AssociatedTypeId = 8
                },
                new EventBlueprint
                {
                    Id = 50,
                    Name = "Supervisar montaje de la mesa principal",
                    Description = "Verificar que el área del pastel y regalos esté correctamente decorada y lista.",
                    DaysBeforeEvent = 0,
                    AssociatedTypeId = 8
                },

                // Tareas de "Seminario/Taller" (9)
                new EventBlueprint
                {
                    Id = 51,
                    Name = "Confirmar materiales y equipos de apoyo",
                    Description = "Revisar proyectores, pizarras, kits de trabajo y hojas informativas.",
                    DaysBeforeEvent = 2,
                    AssociatedTypeId = 9
                },
                new EventBlueprint
                {
                    Id = 52,
                    Name = "Coordinar coffee break y pausas programadas",
                    Description = "Verificar horarios y ubicación de los servicios de catering.",
                    DaysBeforeEvent = 1,
                    AssociatedTypeId = 9
                },
                new EventBlueprint
                {
                    Id = 53,
                    Name = "Supervisar llegada y acreditación de participantes",
                    Description = "Garantizar un flujo ordenado de ingreso y entrega de materiales.",
                    DaysBeforeEvent = 0,
                    AssociatedTypeId = 9
                },

                // Tareas de "Evento de Gala" (10)
                new EventBlueprint
                {
                    Id = 54,
                    Name = "Confirmar protocolo de recepción y alfombra",
                    Description = "Asegurar que el equipo de recepción y acreditaciones esté preparado para recibir invitados VIP.",
                    DaysBeforeEvent = 2,
                    AssociatedTypeId = 10
                },
                new EventBlueprint
                {
                    Id = 55,
                    Name = "Revisar disposición de mesas y etiqueta del evento",
                    Description = "Comprobar que la disposición de asientos respete jerarquías y protocolo formal.",
                    DaysBeforeEvent = 1,
                    AssociatedTypeId = 10
                },
                new EventBlueprint
                {
                    Id = 56,
                    Name = "Coordinar iluminación y música ambiental",
                    Description = "Verificar que la ambientación lumínica y sonora acompañe la estética del evento.",
                    DaysBeforeEvent = 0,
                    AssociatedTypeId = 10
                }
            );
        }
    }
}
