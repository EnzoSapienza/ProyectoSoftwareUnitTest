using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Infrastructrure.Migrations
{
    /// <inheritdoc />
    public partial class blueprintseeding : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "TaskBlueprint",
                columns: new[] { "id", "associated_service_id", "days_before_event", "description", "name", "blueprint_type" },
                values: new object[,]
                {
                    { 1, 1, 60, "Llamar al cliente para confirmar el menú seleccionado para el evento.", "Confirmar menú con el cliente", "service_blueprint" },
                    { 2, 1, 50, "Seleccionar una empresa para subcontratar el catering.", "Elegir proveedor", "service_blueprint" },
                    { 3, 1, 30, "Definir la cantidad de empleados que atenderán a los invitados", "Contar empleados", "service_blueprint" },
                    { 4, 2, 21, "Llamar al cliente para confirmar el menú seleccionado para el evento.", "Confirmar menú con el cliente", "service_blueprint" },
                    { 5, 2, 21, "Seleccionar una empresa para subcontratar el catering.", "Elegir proveedor", "service_blueprint" },
                    { 6, 1, 15, "Definir la cantidad de empleados que atenderán a los invitados", "Contar empleados", "service_blueprint" },
                    { 7, 3, 20, "Llamar al cliente para confirmar el menú seleccionado para el evento.", "Confirmar menú con el cliente", "service_blueprint" },
                    { 8, 3, 15, "Seleccionar una empresa para subcontratar el catering.", "Elegir proveedor", "service_blueprint" },
                    { 9, 4, 7, "Confirmar al fotógrafo el tamaño de las fotos del album.", "Tamaño de album", "service_blueprint" },
                    { 10, 5, 21, "Enviarle las fotos al editor para que prepare el video.", "Enviar fotos", "service_blueprint" },
                    { 11, 5, 14, "Elegir la duración del video.", "Duración del video", "service_blueprint" },
                    { 12, 6, 14, "Llamar al cliente para confirmar si se requieren fotografías de producto, potencias, networking y/o grupales.", "Confirmar tipo de fotografías", "service_blueprint" },
                    { 13, 6, 7, "Definir el tipo de cobertura (formal, documental, artistica, etc.).", "Definir Cobertura", "service_blueprint" },
                    { 14, 6, 14, "Añadir en el timeline un horario de cobertura (inicio y fin).", "Definir horario", "service_blueprint" },
                    { 15, 7, 5, "Verificar el espacio del cumpleaños para conocer condiciones de iluminación y puntos estratégicos para fotografías naturales y grupales.", "Confirmar locación y condiciones de luz", "service_blueprint" },
                    { 16, 7, 3, "Confirmar con el fotógrafo la hora exacta de llegada, acceso al lugar y tiempo estimado de cobertura.", "Coordinar ingreso y horario del fotógrafo", "service_blueprint" },
                    { 17, 7, 2, "Elaborar junto al cliente una lista de fotos imprescindibles como soplado de velas, juegos y fotos familiares.", "Definir lista de momentos clave a capturar", "service_blueprint" },
                    { 18, 8, 15, "Coordinar visita al lugar del evento para definir distribución, puntos de iluminación y alturas de estructuras decorativas.", "Revisión técnica del salón con decorador", "service_blueprint" },
                    { 19, 8, 3, "Coordinar horarios de llegada de flores, mobiliario, luces y texturas para montaje sincronizado sin interferir con otros servicios.", "Confirmar entregas y montaje de proveedores", "service_blueprint" },
                    { 20, 8, 1, "Asegurar tiempos y responsables del retiro de decoración sin afectar el cierre del salón o penalizaciones.", "Verificar plan de desmontaje post evento", "service_blueprint" },
                    { 21, 9, 7, "Establecer zonas de ambientación y puntos de marca según layout aprobado del evento corporativo.", "Definir esquema de montaje según plano del evento", "service_blueprint" },
                    { 22, 9, 5, "Gestionar el ingreso y almacenamiento de materiales de marca, banners o estructuras promocionales antes del montaje.", "Coordinar entrega de materiales corporativos", "service_blueprint" },
                    { 23, 9, 1, "Verificar que colores, proporciones y ubicaciones respeten la identidad visual corporativa y estándares del cliente.", "Supervisar montaje para cumplir lineamientos de marca", "service_blueprint" },
                    { 24, 10, 10, "Seleccionar junto al cliente los elementos decorativos, colores y personajes para garantizar coherencia visual del tema infantil.", "Definir concepto y paleta temática", "service_blueprint" },
                    { 25, 10, 5, "Revisar el lugar del evento para planificar ubicación de fondos, globos y zonas de juegos o dulces.", "Verificar espacio y puntos de instalación", "service_blueprint" },
                    { 26, 10, 0, "Supervisar que el montaje siga el diseño aprobado, asegurando seguridad y estabilidad de estructuras.", "Controlar armado de decoración el día del evento", "service_blueprint" }
                });

            migrationBuilder.InsertData(
                table: "TaskBlueprint",
                columns: new[] { "id", "associated_type_id", "days_before_event", "description", "name", "blueprint_type" },
                values: new object[,]
                {
                    { 27, 1, 7, "Coordinar con los novios, proveedor del salón y transporte el cronograma desde la ceremonia hasta el cierre de la fiesta.", "Confirmar itinerario completo del día", "event_blueprint" },
                    { 28, 1, 1, "Verificar instalación de decoración, sonido, iluminación y mesas según el diseño aprobado.", "Supervisar montaje general", "event_blueprint" },
                    { 29, 1, 2, "Confirmar horarios de arribo de catering, música y fotógrafo para evitar solapamientos.", "Coordinar llegada de proveedores críticos", "event_blueprint" },
                    { 30, 2, 3, "Establecer con el equipo de animación la secuencia de actividades y horarios de inicio.", "Confirmar animadores y horarios de juegos", "event_blueprint" },
                    { 31, 2, 1, "Controlar que el área de juegos y mesas esté protegida y libre de riesgos.", "Verificar montaje de zona infantil segura", "event_blueprint" },
                    { 32, 2, 0, "Confirmar llegada puntual de la torta, dulcería y refrigerios antes del evento.", "Revisar entrega de torta y dulces", "event_blueprint" },
                    { 33, 3, 2, "Comprobar proyectores, micrófonos y conexión a internet para ponentes.", "Verificar equipos audiovisuales y conexión", "event_blueprint" },
                    { 34, 3, 1, "Asegurar que el proceso de ingreso y acreditación sea fluido y esté señalizado.", "Coordinar acreditaciones y registro", "event_blueprint" },
                    { 35, 3, 1, "Sincronizar horarios con moderadores, coffee breaks y paneles de discusión.", "Confirmar tiempos de ponencias y breaks", "event_blueprint" },
                    { 36, 4, 3, "Verificar que todos los participantes del vals conozcan el orden y los tiempos.", "Confirmar ensayo general del vals", "event_blueprint" },
                    { 37, 4, 5, "Comprobar disponibilidad del vestido principal y los cambios de ropa planificados.", "Revisar vestuario y accesorios", "event_blueprint" },
                    { 38, 4, 0, "Asegurar que la decoración esté lista y coordinada con el momento de ingreso.", "Supervisar decoración y entrada de la quinceañera", "event_blueprint" },
                    { 39, 5, 7, "Verificar con la iglesia los horarios y requisitos litúrgicos del evento.", "Confirmar hora y lugar de la ceremonia religiosa", "event_blueprint" },
                    { 40, 5, 2, "Garantizar que el transporte esté disponible al finalizar la ceremonia.", "Coordinar traslado al salón de recepción", "event_blueprint" },
                    { 41, 5, 0, "Comprobar que los souvenirs, decoración y pastel estén listos antes de la llegada de invitados.", "Verificar mesa principal y recuerdos", "event_blueprint" },
                    { 42, 6, 5, "Acordar con dirección los oradores, tiempos y secuencia de presentaciones.", "Definir programa oficial y orden de discursos", "event_blueprint" },
                    { 43, 6, 2, "Asegurar que los logos y banners institucionales estén correctamente ubicados.", "Verificar montaje de marca y señalética", "event_blueprint" },
                    { 44, 6, 1, "Garantizar cobertura audiovisual y comunicación con medios invitados.", "Coordinar registro fotográfico y de prensa", "event_blueprint" },
                    { 45, 7, 3, "Organizar prueba general de protocolo y orden de entrega de diplomas.", "Coordinar ensayos con alumnos y presentadores", "event_blueprint" },
                    { 46, 7, 1, "Asegurar funcionamiento del audio y presentación visual de graduados.", "Verificar sistema de sonido y proyección de nombres", "event_blueprint" },
                    { 47, 7, 0, "Supervisar que los bloques se cumplan y la ceremonia fluya sin retrasos.", "Controlar tiempos del evento y salida de egresados", "event_blueprint" },
                    { 48, 8, 3, "Acordar con el organizador las actividades y tiempos de cada juego.", "Definir dinámica de juegos y regalos", "event_blueprint" },
                    { 49, 8, 1, "Asegurar llegada de dulces y recuerdos decorativos según el tema elegido.", "Confirmar entrega del candy bar y souvenirs", "event_blueprint" },
                    { 50, 8, 0, "Verificar que el área del pastel y regalos esté correctamente decorada y lista.", "Supervisar montaje de la mesa principal", "event_blueprint" },
                    { 51, 9, 2, "Revisar proyectores, pizarras, kits de trabajo y hojas informativas.", "Confirmar materiales y equipos de apoyo", "event_blueprint" },
                    { 52, 9, 1, "Verificar horarios y ubicación de los servicios de catering.", "Coordinar coffee break y pausas programadas", "event_blueprint" },
                    { 53, 9, 0, "Garantizar un flujo ordenado de ingreso y entrega de materiales.", "Supervisar llegada y acreditación de participantes", "event_blueprint" },
                    { 54, 10, 2, "Asegurar que el equipo de recepción y acreditaciones esté preparado para recibir invitados VIP.", "Confirmar protocolo de recepción y alfombra", "event_blueprint" },
                    { 55, 10, 1, "Comprobar que la disposición de asientos respete jerarquías y protocolo formal.", "Revisar disposición de mesas y etiqueta del evento", "event_blueprint" },
                    { 56, 10, 0, "Verificar que la ambientación lumínica y sonora acompañe la estética del evento.", "Coordinar iluminación y música ambiental", "event_blueprint" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "TaskBlueprint",
                keyColumn: "id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "TaskBlueprint",
                keyColumn: "id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "TaskBlueprint",
                keyColumn: "id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "TaskBlueprint",
                keyColumn: "id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "TaskBlueprint",
                keyColumn: "id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "TaskBlueprint",
                keyColumn: "id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "TaskBlueprint",
                keyColumn: "id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "TaskBlueprint",
                keyColumn: "id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "TaskBlueprint",
                keyColumn: "id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "TaskBlueprint",
                keyColumn: "id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "TaskBlueprint",
                keyColumn: "id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "TaskBlueprint",
                keyColumn: "id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "TaskBlueprint",
                keyColumn: "id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "TaskBlueprint",
                keyColumn: "id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "TaskBlueprint",
                keyColumn: "id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "TaskBlueprint",
                keyColumn: "id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "TaskBlueprint",
                keyColumn: "id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "TaskBlueprint",
                keyColumn: "id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "TaskBlueprint",
                keyColumn: "id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "TaskBlueprint",
                keyColumn: "id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "TaskBlueprint",
                keyColumn: "id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "TaskBlueprint",
                keyColumn: "id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "TaskBlueprint",
                keyColumn: "id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "TaskBlueprint",
                keyColumn: "id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "TaskBlueprint",
                keyColumn: "id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "TaskBlueprint",
                keyColumn: "id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "TaskBlueprint",
                keyColumn: "id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "TaskBlueprint",
                keyColumn: "id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "TaskBlueprint",
                keyColumn: "id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "TaskBlueprint",
                keyColumn: "id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "TaskBlueprint",
                keyColumn: "id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "TaskBlueprint",
                keyColumn: "id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "TaskBlueprint",
                keyColumn: "id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "TaskBlueprint",
                keyColumn: "id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "TaskBlueprint",
                keyColumn: "id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "TaskBlueprint",
                keyColumn: "id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "TaskBlueprint",
                keyColumn: "id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "TaskBlueprint",
                keyColumn: "id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "TaskBlueprint",
                keyColumn: "id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "TaskBlueprint",
                keyColumn: "id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "TaskBlueprint",
                keyColumn: "id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "TaskBlueprint",
                keyColumn: "id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "TaskBlueprint",
                keyColumn: "id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "TaskBlueprint",
                keyColumn: "id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "TaskBlueprint",
                keyColumn: "id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "TaskBlueprint",
                keyColumn: "id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "TaskBlueprint",
                keyColumn: "id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "TaskBlueprint",
                keyColumn: "id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "TaskBlueprint",
                keyColumn: "id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "TaskBlueprint",
                keyColumn: "id",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "TaskBlueprint",
                keyColumn: "id",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "TaskBlueprint",
                keyColumn: "id",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "TaskBlueprint",
                keyColumn: "id",
                keyValue: 53);

            migrationBuilder.DeleteData(
                table: "TaskBlueprint",
                keyColumn: "id",
                keyValue: 54);

            migrationBuilder.DeleteData(
                table: "TaskBlueprint",
                keyColumn: "id",
                keyValue: 55);

            migrationBuilder.DeleteData(
                table: "TaskBlueprint",
                keyColumn: "id",
                keyValue: 56);
        }
    }
}
