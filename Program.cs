// See https://aka.ms/new-console-template for more information

using ejercicioS2;

class Program
{
    static void Main(string[] args)
    {
        var context = new UniversidadContext();

        var estudiante = new Estudiante
        {
            Nombre = "Juan Perez",
            Email = "juan@test.com",
            Activo = true
        };

        context.agregar(estudiante);
        Console.WriteLine($"Estudiante: {estudiante.Nombre} " +
                          $"(ID: {estudiante.Id}) " +
                          $"(Email: {estudiante.Email}) " +
                          $"(Activo: {estudiante.Activo})");

        Console.WriteLine($"Total de estudiantes registrados: {context.Estudiantes.Count}");

        var estudiante2 = new Estudiante
        {
            Nombre = "Carlos Valderrama",
            Email = "carlos@test.com",
            Activo = false
        };

        context.agregar(estudiante2);
        Console.WriteLine($"Estudiante: {estudiante2.Nombre} " +
                          $"(ID: {estudiante2.Id}) " +
                          $"(Email: {estudiante2.Email}) " +
                          $"(Activo: {estudiante2.Activo})");

        Console.WriteLine($"Total de estudiantes registrados: {context.Estudiantes.Count}");

        var estudiante3 = new Estudiante
        {
            Nombre = "Jose Funes",
            Email = "jose.funes",
            Activo = true
        };

        Console.WriteLine($"Estudiante: {estudiante3.Nombre} " +
                          $"(ID: {estudiante3.Id}) " +
                          $"(Email: {estudiante3.Email}) " +
                          $"(Activo: {estudiante3.Activo})");

        Console.WriteLine($"Total de estudiantes registrados: {context.Estudiantes.Count}");


        //PROFESORES!!!


        var profesor1 = new Profesor
        {
            Nombre = "Jonathan Perez",
            Email = "jonathan.perez@gmail.com",
            Especializacion = "programacion web"
        };

        context.agregarProfesor(profesor1);
        {
            Console.WriteLine($"(ID: {profesor1.Nombre}) " +
                              $"(ID: {profesor1.Id}) " +
                              $"(Email: {profesor1.Email}) " +
                              $"(Especializacion: {profesor1.Especializacion})");

        }
        
        var profesor2 = new Profesor
        {
            Nombre = "Antonio lopez",
            Email = "Antonio.lopez@gmail.com",
            Especializacion = "matematica discreta"
        };

        context.agregarProfesor(profesor2);
        {
            Console.WriteLine($"(ID: {profesor2.Nombre}) " +
                              $"(ID: {profesor2.Id}) " +
                              $"(Email: {profesor2.Email}) " +
                              $"(Especializacion: {profesor2.Especializacion})");

        }
        
        var profesor3 = new Profesor
        {
            Nombre = "Pablo Gomez",
            Email = "pablo.gomez@gmail.com",
            Especializacion = "Programacion Movil"
        };

        context.agregarProfesor(profesor3);
        {
            Console.WriteLine($"(ID: {profesor3.Nombre}) " +
                              $"(ID: {profesor3.Id}) " +
                              $"(Email: {profesor3.Email}) " +
                              $"(Especializacion: {profesor3.Especializacion})");

        }
        
        //adicion de cursos
        
        var curso1 = new Curso
        {
            Nombre = "Fundamentos de Programación",
            unidadesValorativas = 3,
            ProfesorId = profesor1.Id
        };

        var curso2 = new Curso
        {
            Nombre = "Álgebra Lineal",
            unidadesValorativas = 4,
            ProfesorId = profesor2.Id
        };

        var curso3 = new Curso
        {
            Nombre = "Desarrollo de Apps Móviles",
            unidadesValorativas = 5,
            ProfesorId = profesor3.Id
        };

        var curso4 = new Curso
        {
            Nombre = "Diseño de Interfaces Web",
            unidadesValorativas = 2,
            ProfesorId = profesor1.Id
        };

        context.agregarCurso(curso1);
        context.agregarCurso(curso2);
        context.agregarCurso(curso3);
        context.agregarCurso(curso4);

        Console.WriteLine("\n--- Cursos Registrados ---");
        foreach (var curso in context.Cursos)
        {
            Console.WriteLine($"ID: {curso.Id}, Nombre: {curso.Nombre}, UV: {curso.unidadesValorativas}, ProfesorId:{curso.ProfesorId}");
        }
        
        Console.WriteLine("\n--- Profesores con especialización en 'Programación' ---");
        var profesoresProgramacion = context.ObtenerProfesoresPorEspecializacion("Programación");
        foreach (var prof in profesoresProgramacion)
        {
            Console.WriteLine($"Nombre: {prof.Nombre}, Especialización: {prof.Especializacion}");
        }
        
        Console.WriteLine("\n--- Actualizando unidades valorativas del curso 1 ---");
        context.ActualizarUnidadesValorativas(curso1.Id, 4);
    }
}

