class Cliente
{
    private string nombre;
    private string dni;
    private string telefono;
    private DateOnly fechaNacimiento;
    private Plan plan;

    public string Nombre {get {return this.nombre;} set{nombre = value;}}
    public string Dni {get {return this.dni;} set{dni = value;}}
    public string Telefono {get {return this.telefono;} set{telefono = value;}}
    public DateOnly FechaNacimiento {get {return this.fechaNacimiento;} set{fechaNacimiento = value;}}
    public Plan Plan {get {return this.plan;} set{plan = value;}}
}