using Microsoft.AspNetCore.Components;
using System.Linq;

public class PlanosBase : ComponentBase
{
    protected string? filtro1, filtro2, filtro3, filtro4, filtro5, filtro6, filtro7;
    protected List<ItemTabla> resultados = new();

    protected void Buscar()
    {
        var todos = new List<ItemTabla>
        {
            new ItemTabla {
                Id = 1,
                Fecha = "2024-01-15",
                Descripcion = "Plano general del conjunto hidráulico",
                IdentificadorPlano = "11-001",
                Tamano = "A1",
                Revision = "B",
                SubRevision = "2",
                Dibujante = "Juan Pérez",
                Estado = "Activo"
            },
            new ItemTabla {
                Id = 2,
                Fecha = "2024-02-20",
                Descripcion = "Croquis de soporte estructural",
                IdentificadorPlano = "21-005",
                Tamano = "A3",
                Revision = "A",
                SubRevision = "1",
                Dibujante = "María López",
                Estado = "Descontinuado"
            },
            new ItemTabla {
                Id = 3,
                Fecha = "2024-03-10",
                Descripcion = "Pieza soporte base motor",
                IdentificadorPlano = "22-012",
                Tamano = "A4",
                Revision = "C",
                SubRevision = "1",
                Dibujante = "Carlos Díaz",
                Estado = "Activo"
            },
            new ItemTabla {
                Id = 4,
                Fecha = "2024-04-05",
                Descripcion = "Conjunto CCMM bomba vertical",
                IdentificadorPlano = "31-008",
                Tamano = "A2",
                Revision = "B",
                SubRevision = "3",
                Dibujante = "Laura Torres",
                Estado = "Activo"
            },
            new ItemTabla {
                Id = 5,
                Fecha = "2024-05-11",
                Descripcion = "Curvas hidráulicas modelo X",
                IdentificadorPlano = "14-010",
                Tamano = "A1",
                Revision = "A",
                SubRevision = "1",
                Dibujante = "Pedro Gutiérrez",
                Estado = "Activo"
            },
            new ItemTabla {
                Id = 6,
                Fecha = "2024-06-15",
                Descripcion = "Plano eléctrico general",
                IdentificadorPlano = "50-001",
                Tamano = "A3",
                Revision = "C",
                SubRevision = "2",
                Dibujante = "Ana Ramos",
                Estado = "Activo"
            },
            new ItemTabla {
                Id = 7,
                Fecha = "2024-07-22",
                Descripcion = "Esquema general hidráulico",
                IdentificadorPlano = "04-003",
                Tamano = "A0",
                Revision = "D",
                SubRevision = "1",
                Dibujante = "Diego Castro",
                Estado = "Descontinuado"
            },
            new ItemTabla {
                Id = 8,
                Fecha = "2024-08-03",
                Descripcion = "Plano de control internamiento",
                IdentificadorPlano = "CI-015",
                Tamano = "A2",
                Revision = "A",
                SubRevision = "1",
                Dibujante = "Lucía Vargas",
                Estado = "Activo"
            },
            new ItemTabla {
                Id = 9,
                Fecha = "2024-09-09",
                Descripcion = "Plano soporte motor lateral",
                IdentificadorPlano = "21-018",
                Tamano = "A1",
                Revision = "B",
                SubRevision = "2",
                Dibujante = "Miguel Herrera",
                Estado = "Activo"
            },
            new ItemTabla {
                Id = 10,
                Fecha = "2024-10-01",
                Descripcion = "Croquis de piezas del eje central",
                IdentificadorPlano = "42-005",
                Tamano = "A3",
                Revision = "E",
                SubRevision = "4",
                Dibujante = "Sofía Morales",
                Estado = "Activo"
            },
            new ItemTabla {
                Id = 11,
                Fecha = "2024-10-14",
                Descripcion = "Plano hidráulico general serie 200",
                IdentificadorPlano = "11-020",
                Tamano = "A0",
                Revision = "A",
                SubRevision = "1",
                Dibujante = "Ricardo Vega",
                Estado = "Activo"
            },
            new ItemTabla {
                Id = 12,
                Fecha = "2024-11-05",
                Descripcion = "Pieza de soporte con refuerzo",
                IdentificadorPlano = "22-030",
                Tamano = "A2",
                Revision = "F",
                SubRevision = "2",
                Dibujante = "Mónica Fernández",
                Estado = "Descontinuado"
            },
            new ItemTabla {
                Id = 13,
                Fecha = "2024-11-20",
                Descripcion = "Conjunto CCMM con mejoras",
                IdentificadorPlano = "31-021",
                Tamano = "A3",
                Revision = "G",
                SubRevision = "1",
                Dibujante = "Esteban Cruz",
                Estado = "Activo"
            },
            new ItemTabla {
                Id = 14,
                Fecha = "2024-12-02",
                Descripcion = "Plano de laboratorio de pruebas",
                IdentificadorPlano = "LP-007",
                Tamano = "A4",
                Revision = "A",
                SubRevision = "1",
                Dibujante = "Valeria Ramos",
                Estado = "Activo"
            },
            new ItemTabla {
                Id = 15,
                Fecha = "2025-01-10",
                Descripcion = "Modelo de terceros bomba tipo Z",
                IdentificadorPlano = "54-002",
                Tamano = "A1",
                Revision = "B",
                SubRevision = "1",
                Dibujante = "Germán Silva",
                Estado = "Activo"
            },
            new ItemTabla {
                Id = 16,
                Fecha = "2025-02-05",
                Descripcion = "Desarrollo piezas hidráulicas",
                IdentificadorPlano = "72-009",
                Tamano = "A3",
                Revision = "C",
                SubRevision = "2",
                Dibujante = "Camila Ruiz",
                Estado = "Activo"
            },
            new ItemTabla {
                Id = 17,
                Fecha = "2025-03-14",
                Descripcion = "Curvas hidráulicas modelo Y",
                IdentificadorPlano = "14-022",
                Tamano = "A2",
                Revision = "B",
                SubRevision = "1",
                Dibujante = "Juan Pérez",
                Estado = "Descontinuado"
            },
            new ItemTabla {
                Id = 18,
                Fecha = "2025-04-07",
                Descripcion = "Pieza soporte motor pequeño",
                IdentificadorPlano = "22-040",
                Tamano = "A4",
                Revision = "A",
                SubRevision = "1",
                Dibujante = "María López",
                Estado = "Activo"
            },
            new ItemTabla {
                Id = 19,
                Fecha = "2025-05-12",
                Descripcion = "Plano general conjunto soporte",
                IdentificadorPlano = "21-011",
                Tamano = "A2",
                Revision = "B",
                SubRevision = "3",
                Dibujante = "Carlos Díaz",
                Estado = "Activo"
            },
            new ItemTabla {
                Id = 20,
                Fecha = "2025-06-20",
                Descripcion = "Esquema general CCMM",
                IdentificadorPlano = "04-020",
                Tamano = "A1",
                Revision = "A",
                SubRevision = "1",
                Dibujante = "Laura Torres",
                Estado = "Activo"
            },
            new ItemTabla {
                Id = 21,
                Fecha = "2025-07-30",
                Descripcion = "Plano desarrollo conjunto bomba",
                IdentificadorPlano = "71-005",
                Tamano = "A0",
                Revision = "C",
                SubRevision = "2",
                Dibujante = "Pedro Gutiérrez",
                Estado = "Activo"
            },
            new ItemTabla {
                Id = 22,
                Fecha = "2025-08-18",
                Descripcion = "Plano soporte lateral con refuerzo",
                IdentificadorPlano = "21-025",
                Tamano = "A3",
                Revision = "D",
                SubRevision = "1",
                Dibujante = "Ana Ramos",
                Estado = "Activo"
            }
        };

        // Filtrado dinámico
        var query = todos.AsQueryable();

        if (!string.IsNullOrWhiteSpace(filtro2))
            query = query.Where(x => x.Descripcion.StartsWith(filtro2));

        if (!string.IsNullOrWhiteSpace(filtro3))
            query = query.Where(x => x.IdentificadorPlano.Contains(filtro3, StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(filtro4))
            query = query.Where(x => x.Tamano == filtro4);

        if (!string.IsNullOrWhiteSpace(filtro5))
            query = query.Where(x => x.Revision == filtro5);

        if (!string.IsNullOrWhiteSpace(filtro6))
            query = query.Where(x => x.SubRevision == filtro6);

        if (!string.IsNullOrWhiteSpace(filtro7))
            query = query.Where(x => x.Dibujante.Contains(filtro7, StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(filtro1))
            query = query.Where(x => x.Fecha == filtro1);

        resultados = query.ToList();
    }

    protected void LimpiarFiltros()
    {
        filtro1 = filtro2 = filtro3 = filtro4 = filtro5 = filtro6 = filtro7 = null;
        resultados.Clear();
    }

    protected string GetEstadoBadge(string? estado)
    {
        return estado switch
        {
            "Activo" => "bg-success",
            "Descontinuado" => "bg-secondary",
            _ => "bg-info"
        };
    }

    public class ItemTabla
    {
        public int Id { get; set; }
        public string? Fecha { get; set; }
        public string? Descripcion { get; set; }
        public string? IdentificadorPlano { get; set; }
        public string? Tamano { get; set; }
        public string? Revision { get; set; }
        public string? SubRevision { get; set; }
        public string? Dibujante { get; set; }
        public string? Estado { get; set; }
    }
}
