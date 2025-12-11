using System;
using System.Collections.Generic;

namespace ProyectoFinal.Models;

public partial class Factura
{
    public int IdFactura { get; set; }

    public int IdPasajero { get; set; }

    public int IdMedioPago { get; set; }

    public Pasajero Pasajero { get; set; } = null!;

    public MedioPago MedioPago { get; set; } = null!;

}
