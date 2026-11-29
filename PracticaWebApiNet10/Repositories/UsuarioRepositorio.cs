using Microsoft.EntityFrameworkCore;
using PracticaWebApiNet10.Data;
using PracticaWebApiNet10.Models;

namespace PracticaWebApiNet10.Repositories;

public class UsuarioRepositorio : IUsuarioRepositorio
{
    private readonly PracticaDbContext _context;

    public UsuarioRepositorio(PracticaDbContext context)
    {
        _context = context;
    }

    public async Task<List<Usuario>> ObtenerTodosAsync()
    {
        return await _context.Usuarios.AsNoTracking().ToListAsync();
    }

    public async Task<Usuario?> ObtenerPorIdAsync(int id)
    {
        return await _context.Usuarios
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == id);
    }

    public async Task<Usuario> AgregarAsync(Usuario usuario)
    {
        _context.Usuarios.Add(usuario);
        await _context.SaveChangesAsync();
        return usuario;
    }

    public async Task<bool> ActualizarAsync(Usuario usuario)
    {
        var existente = await _context.Usuarios.FindAsync(usuario.Id);
        if (existente == null)
        {
            return false;
        }

        existente.Name = usuario.Name;
        existente.Email = usuario.Email;
        existente.Password = usuario.Password;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> EliminarAsync(int id)
    {
        var existente = await _context.Usuarios.FindAsync(id);
        if (existente == null)
        {
            return false;
        }

        _context.Usuarios.Remove(existente);
        await _context.SaveChangesAsync();
        return true;
    }
}

/*
Notas originales de la implementación en memoria, conservadas como referencia de estudio.

using PracticaWebApiNet10.Models; // Esto permite que la clase UsuarioRepositorio pueda utilizar la clase Usuario sin necesidad de especificar su espacio de nombres completo.
using System.Security.Cryptography.X509Certificates; // Aquí se está importando el espacio de nombres PracticaWebApiNet10.Models, que contiene la definición de la clase Usuario.
                                                     

namespace PracticaWebApiNet10.Repositories
{
    public class UsuarioRepositorio // Un repositorio es una clase que se encarga de manejar la lógica de acceso a datos para una entidad específica, en este caso, la entidad Usuario.
                                    // La clase UsuarioRepositorio se encuentra en la carpeta Repositories, ya que su función principal es actuar como un intermediario entre la aplicación y la fuente de datos (base de datos, archivo, etc.).
                                    // Su responsabilidad es proporcionar métodos para realizar operaciones CRUD (Crear, Leer, Actualizar y Eliminar) sobre los objetos de tipo Usuario.
                                    // En este caso, el repositorio está simulando una base de datos en memoria utilizando una lista de usuarios.
    {
        private readonly List<Usuario> _usuarios; // Aquí se declara la variable
                                                  // Simulando una base de datos en memoria
                                                  // _usuarios es el nombre del objeto que representa la lista de usuarios en memoria.
                                                  // Es un objeto de tipo List<> donde se almacenan objetos de tipo Usuario. Esta lista funciona solo durante la ejecución de la aplicación y
                                                  // se pierde cuando la aplicación se detiene, esto debido a que cuando se reinicia la aplicación, la memoria se limpia y los datos almacenados en ella se pierden.
                                                  // readonly es un modificador de acceso que indica que la variable _usuarios solo puede ser asignada una vez, ya sea en su declaración o en el constructor de la clase.
                                                  // Esto garantiza que la lista de usuarios no pueda ser reemplazada por otra lista después de su inicialización.
                                                  //
                                                  // Al decir que se asigna solo una vez, significa que no se puede hacer algo como:
                                                  // _usuarios = new List<Usuario>(); una vez que se ha asignado una lista de usuarios a la variable _usuarios, no se puede volver a asignar otra lista diferente.        
                                                  // Esto no es permitido después de la inicialización. Es decir, una vez que se a esta variable se le asigna una lista de usuarios, no se puede cambiar a otra lista diferente.
                                                  // Sin embargo, los elementos dentro de la lista pueden ser modificados, agregados o eliminados. No se puede sobreescribir la lista completa, pero sí se puede modificar su contenido.

        public UsuarioRepositorio() // Constructor de la clase UsuarioRepositorio, el constructor es un método especial que se llama automáticamente cuando se crea una instancia de la clase.
                                    // Su propósito es inicializar los objetos de la clase y establecer sus valores iniciales.
        {
            _usuarios = new List<Usuario>() //aquí estoy inicializando la lista de usuarios, primero declaro una nueva lista que la asigno a la variable _usuarios.
                                            //new es una palabra clave que se utiliza para crear una nueva instancia de un objeto. En este caso, se está creando una nueva lista de usuarios.
                                            //List es una clase genérica que representa una colección de objetos del mismo tipo. En este caso, se está creando una lista de objetos de tipo Usuario.
                                            //Usuario es la clase que representa a un usuario en la aplicación. Cada objeto de tipo Usuario tiene propiedades como Id, Name, Email y Password, eso se puede ver en la clase Usuario en el archivo Models/Usuario.cs.
                                            // Los paréntesis () al final de List<Usuario>() indican que se está llamando al constructor de la clase List para crear una nueva instancia de la lista.
            { //se abren llaves para indicar que se va a inicializar la lista con algunos elementos de tipo Usuario. Este objeto es como una variable local en C, donde esta variable existe
              //solo dentro de una función, por eso se asigna a la variable _usuarios (variable de instancia), para que pueda ser utilizada en toda la clase UsuarioRepositorio.
                new Usuario { Id= 1, Name= "Tintín 1", Email="tintin1@example.com", Password="12345"},
                new Usuario { Id= 2, Name= "Tintín 2", Email="tintin2@example.com", Password="12345"},
                new Usuario { Id= 3, Name= "Tintín 3", Email="tintin3@example.com", Password="12345"}
            }; //también se podría crear la lista de usuarios en una variable local dentro del constructor y después asignarla a la variable _usuarios, pero es más eficiente inicializarla directamente en la variable de instancia.

        }

        // Ahora vienen los métodos que permitirán acceder a la lista de usuarios y realizar operaciones sobre ella, como obtener todos los usuarios, obtener un usuario por su Id,
        // agregar un nuevo usuario, actualizar un usuario existente y eliminar un usuario.

        public List<Usuario> ObtenerTodos() // Este método devuelve la lista completa de usuarios almacenados en memoria.
        {
            return _usuarios; // Devuelve la lista de usuarios almacenada en la variable _usuarios.
        }

        public Usuario ObtenerPorId(int id) // Este método recibe un parámetro id de tipo int y devuelve un objeto de tipo Usuario que coincide con el Id proporcionado.
        {
            return _usuarios.FirstOrDefault(u => u.Id == id); // Devuelve el primer usuario que coincide con el Id proporcionado, o null si no se encuentra ningún usuario con ese Id.
            //si pusieramos este método solo usando if, sería algo como:
            //foreach (var usuario in _usuarios)
            //{
            //    if (usuario.Id == id)
            //    {
            //        return usuario;
            //    }
            //}
            //return null;
        }

        public void Agregar(Usuario usuario) // Este método recibe un objeto de tipo Usuario y lo agrega a la lista de usuarios almacenada en memoria.
        {
            _usuarios.Add(usuario); // Agrega el usuario proporcionado a la lista de usuarios almacenada en la variable _usuarios.
        }

        public bool Actualizar(int id, Usuario usuario)
        {
            int indice = _usuarios.FindIndex(u => u.Id == id);

            if (indice == -1)
            {
                return false;
            }

            usuario.Id = id;
            _usuarios[indice] = usuario;
            return true;
        }

        public bool Eliminar(int id)
        {
            var usuario = ObtenerPorId(id);

            if (usuario == null)
            {
                return false;
            }

            return _usuarios.Remove(usuario);
        }

    }
}
*/
