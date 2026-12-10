using System;
using System.Collections.Generic;
using System.Text;

using Microsoft.AspNetCore.Identity;

namespace Hotel.Domen;

public class Zaposleni : IdentityUser
{
    public string Ime { get; set; } = "";
    public string Prezime { get; set; } = "";
}
