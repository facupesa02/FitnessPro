class Suscripcion
{
    private static int contador = 1;
    private int id;
    private Cliente cliente;
    private Plan plan;
 
    public int Id { get { return this.id; } }
    public Cliente Cliente { get { return this.cliente; } set { cliente = value; } }
    public Plan Plan { get { return this.plan; }    set { plan = value; } }
    
    public Suscripcion(Cliente cliente, Plan plan)
    {
        this.id = contador++;
        this.cliente = cliente;
        this.plan = plan;
    }
}