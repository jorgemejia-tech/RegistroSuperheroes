using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

public static class RepositorioHeroes
{
    private static readonly string RutaArchivo =
        Path.Combine(Application.StartupPath, "superheroes.dat");

    private const char Separador = '|';

    public static List<Superheroe> ObtenerTodos()
    {
        var lista = new List<Superheroe>();
        if (!File.Exists(RutaArchivo)) return lista;

        foreach (var linea in File.ReadAllLines(RutaArchivo))
        {
            if (string.IsNullOrWhiteSpace(linea)) continue;
            var partes = linea.Split(Separador);
            if (partes.Length < 6) continue;

            lista.Add(new Superheroe
            {
                Codigo = partes[0],
                NombreHeroe = partes[1],
                IdentidadSecreta = partes[2],
                FechaDebut = DateTime.Parse(partes[3]),
                Poder = partes[4],
                Equipo = partes[5]
            });
        }
        return lista;
    }

    public static void GuardarTodos(List<Superheroe> lista)
    {
        var lineas = lista.Select(h => string.Join(Separador.ToString(), new[]
        {
            Limpiar(h.Codigo), Limpiar(h.NombreHeroe), Limpiar(h.IdentidadSecreta),
            h.FechaDebut.ToString("o"), Limpiar(h.Poder), Limpiar(h.Equipo)
        }));
        File.WriteAllLines(RutaArchivo, lineas);
    }

    public static bool Existe(string codigo) =>
        ObtenerTodos().Any(h => h.Codigo == codigo);

    public static void Agregar(Superheroe heroe)
    {
        var lista = ObtenerTodos();
        lista.Add(heroe);
        GuardarTodos(lista);
    }

    public static bool Actualizar(Superheroe heroe)
    {
        var lista = ObtenerTodos();
        var existente = lista.FirstOrDefault(h => h.Codigo == heroe.Codigo);
        if (existente == null) return false;

        existente.NombreHeroe = heroe.NombreHeroe;
        existente.IdentidadSecreta = heroe.IdentidadSecreta;
        existente.FechaDebut = heroe.FechaDebut;
        existente.Poder = heroe.Poder;
        existente.Equipo = heroe.Equipo;

        GuardarTodos(lista);
        return true;
    }

    public static bool Eliminar(string codigo)
    {
        var lista = ObtenerTodos();
        var eliminado = lista.RemoveAll(h => h.Codigo == codigo) > 0;
        if (eliminado) GuardarTodos(lista);
        return eliminado;
    }

    private static string Limpiar(string texto) =>
        (texto ?? string.Empty).Replace(Separador, ' ');
}