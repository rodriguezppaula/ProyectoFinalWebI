using System;
using System.Collections.Generic;

namespace ProyectoFinal.Models;

public partial class Tiquete
{
    public int IdTiquete { get; set; }

    public string Destino { get; set; } = null!;

    public string Origen { get; set; } = null!;

    public string? HoraSalida { get; set; }

    public double Costo { get; set; }

    public int IdPasajero { get; set; }

    public int IdFactura { get; set; }

    // Navegación hacia pasajero
    public virtual Pasajero Pasajero { get; set; } = null!;
}
