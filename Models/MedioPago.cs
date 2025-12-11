using System;
using System.Collections.Generic;

namespace ProyectoFinal.Models;

public partial class MedioPago
{
    public int IdMedioPago { get; set; }

    public string Tipo { get; set; } = null!;
    public ICollection<Factura> Facturas { get; set; } = new List<Factura>();
}
