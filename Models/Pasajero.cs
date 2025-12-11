using System;
using System.Collections.Generic;

namespace ProyectoFinal.Models;

public partial class Pasajero
{
    public int IdPasajero { get; set; }

    public string Nombre { get; set; } = null!;

    public string Apellido { get; set; } = null!;

    public string Correo { get; set; } = null!;

    public string Celular { get; set; } = null!;

    public virtual ICollection<Tiquete> Tiquetes { get; set; } = new HashSet<Tiquete>();
    public virtual ICollection<Factura> Facturas { get; set; } = new HashSet<Factura>();


}
