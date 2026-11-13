namespace PracticaWebApiNet10.Models
{
    public class Usuario
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;

        // La clase Usuario esta en la carpeta Models debido a que representa un modelo de datos que se utiliza en la aplicación para representar a un usuario.
        // Los modelos de datos son clases que definen la estructura de los datos que se utilizan en la aplicación, y se utilizan para transferir datos entre diferentes capas de la aplicación,
        // como la capa de presentación, la capa de negocio y la capa de acceso a datos.
        //
        // Los modelos son como una traducción de los datos que se almacenan en la base de datos a un formato que se puede utilizar en la aplicación, no usa tablas, sino que se usan clases y objetos para representar los datos.
        // Por ejemplo, la clase Usuario tiene propiedades como Id, Name, Email y Password, que representan los datos de un usuario en la aplicación.
        //
        // Hasta aquí se pueden ver los 4 atributos que tiene la clase Usuario, los cuales son Id, Name, Email y Password.
        //
        // Cuando no se escribe un constructor en la clase Usuario, el compilador de C# genera automáticamente un constructor por defecto sin parámetros.
        // Este constructor por defecto inicializa los atributos de la clase con sus valores predeterminados.
    }
}
