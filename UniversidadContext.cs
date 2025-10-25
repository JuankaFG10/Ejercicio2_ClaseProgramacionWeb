namespace ejercicioS2;
using System.Linq;
using System;
using System.Collections.Generic;

public class UniversidadContext
{
    public List<Estudiante> Estudiantes { get; set; } = new List<Estudiante>();
    public List<Profesor> Profesores { get; set; } = new List<Profesor>();
    public List<Curso> Cursos { get; set; } = new List<Curso>();

    //Adicion de Estudiantes
    public void agregar(Estudiante estudiante)
    {
        estudiante.Id = Estudiantes.Count + 1;
        Estudiantes.Add(estudiante);
    }

    //Adicion de profesores
    public void agregarProfesor(Profesor profesor)
    {
        profesor.Id =  Profesores.Count + 1;
        Profesores.Add(profesor);
    }

    //Adicion de Cursos
    public void agregarCurso(Curso curso)
    {
        curso.Id = Cursos.Count + 1;
        Cursos.Add(curso);
    }

    //Buscar Estudiante
    public Estudiante BuscarEstudianteEmail(string email)
    
    {
        return Estudiantes.FirstOrDefault(e => 
            e.Email != null && 
            e.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
    }
    
    //Obtener Profesores por especializacion
    public List<Profesor> ObtenerProfesoresPorEspecializacion(string especializacion)
    {
        return Profesores
            .Where(p => p.Especializacion != null &&
                        p.Especializacion.IndexOf(especializacion, StringComparison.OrdinalIgnoreCase) >= 0)
            .OrderBy(p => p.Nombre)
            .ToList();
    }


    public void ActualizarUnidadesValorativas(int cursoId, int nuevasUnidades)
    {
        if (nuevasUnidades < 1 || nuevasUnidades > 5)
        {
            Console.WriteLine("Número incorrecto: Las unidades deben ser entre 1 y 5");
            return;
        }

        var curso = Cursos.FirstOrDefault(c => c.Id == cursoId);

        if (curso != null)
        {
            curso.unidadesValorativas = nuevasUnidades;
            Console.WriteLine($"Las unidades valorativas del curso '{curso.Nombre}' han sido actualizadas a {nuevasUnidades}.");
        }
        else
        {
            Console.WriteLine("Error: curso no encontrado");
        }
    }
        
        
    

    }
