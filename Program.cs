using System;
using System.Collections.Generic;

class FitnessPro
{
    static List<Cliente> clientes = new List<Cliente>();
    static List<Plan> planes = new List<Plan>();
    static List<Suscripcion> suscripciones = new List<Suscripcion>();

    static void Main()
    {
        bool salir = false;

        Console.WriteLine("-- Bienvenido a fitnesspro --");

        while (!salir)
        {
            Console.WriteLine("");
            Console.WriteLine("--- MENU PRINCIPAL ---");
            Console.WriteLine("1. Inscribir cliente");
            Console.WriteLine("2. Gestionar planes");
            Console.WriteLine("3. Ver suscripciones");
            Console.WriteLine("4. Salir");
            Console.WriteLine("");
            Console.WriteLine("Seleccione una opcion:");

            int opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1: 
                    InscribirCliente(); 
                    break;

                case 2: 
                    MenuPlanes();       
                    break;

                case 3: 
                    VerSuscripciones(); 
                    break;

                case 4: 
                    salir = true;       
                    break;

                default:
                    Console.WriteLine("Opcion invalida.");
                    break;
            }
        }

        Console.WriteLine("");
        Console.WriteLine("Hasta pronto!");
    }

    static void InscribirCliente()
    {
        if (planes.Count == 0)
        {
            Console.WriteLine("");
            Console.WriteLine("No hay planes disponible, agregue uno primero.");
            return;
        }

        Console.WriteLine("");
        Console.WriteLine("--- Inscripcion de cliente ---");
        Console.WriteLine("");
        
        Cliente c = new Cliente();

        Console.WriteLine("Nombre y apellido:");
        string nombre = Console.ReadLine();

        if (nombre == "") 
        { 
            Console.WriteLine("El nombre no puede estar vacio."); 
            Console.WriteLine("");

            return; 
        }

        c.Nombre = nombre;

        Console.WriteLine("DNI:");
        string dni = Console.ReadLine();
        Console.WriteLine("");

        if (dni == "") 
        { 
            Console.WriteLine("El DNI no puede estar vacio."); 
            Console.WriteLine("");

            return; 
        }

        c.Dni = dni;

        Console.WriteLine("Telefono:");
        c.Telefono = Console.ReadLine();

        Console.WriteLine("");

        DateOnly fechaNac;

        while (true)
        {
            Console.WriteLine("Fecha de nacimiento (dd/mm/yyyy):");
            if (DateOnly.TryParseExact(
                    Console.ReadLine(),
                    "dd/MM/yyyy",
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None,
                    out fechaNac))
            {
                c.FechaNacimiento = fechaNac;
                break;
            }
            Console.WriteLine("Formato inválido. Intente nuevamente (dd/mm/yyyy).");
        }

        Console.WriteLine("");
        Console.WriteLine("Planes disponibles:");
        Console.WriteLine("");

        for (int i = 0; i < planes.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {planes[i].TipoPlan} ${planes[i].Precio}");
        }
            
        int numPlan;

        while (true)
        {
            Console.WriteLine("Seleccione el numero de plan: ");
            numPlan = int.Parse(Console.ReadLine());

            if (numPlan >= 1 && numPlan <= planes.Count)
                break;

            Console.WriteLine("Opcion invalida.");
            Console.WriteLine("");
        }

        c.Plan = planes[numPlan - 1];

        clientes.Add(c);

        Suscripcion s = new Suscripcion(c, c.Plan);

        suscripciones.Add(s);

        Console.WriteLine("");
        Console.WriteLine("Cliente inscripto correctamente.");
    }

    static void MenuPlanes()
    {
        bool volver = false;

        while (!volver)
        {
            Console.WriteLine("");
            Console.WriteLine("--- Gestion de planes ---");
            Console.WriteLine("1. Agregar plan");
            Console.WriteLine("2. Ver planes");
            Console.WriteLine("3. Volver");
            Console.WriteLine("");
            Console.WriteLine("Seleccione una opcion:");
            Console.WriteLine("");

            int op = int.Parse(Console.ReadLine());

            switch (op)
            {
                case 1:
                    AgregarPlan(); 
                    break;

                case 2: 
                    VerPlanes();   
                    break;

                case 3: 
                    volver = true; 
                    break;

                default: 
                    Console.WriteLine("Opcion invalida."); 
                    break;
            }
        }
    }

    static void AgregarPlan()
    {
        Console.WriteLine("");
        Console.WriteLine("Nombre del plan:");
        string nombre = Console.ReadLine();

        Console.WriteLine("");

        if (nombre == "")
        { 
            Console.WriteLine("El nombre no puede estar vacio."); 
            Console.WriteLine("");
            return; 
        }

        double precio;

        while (true)
        {
            Console.WriteLine("Precio mensual:");
            precio = double.Parse(Console.ReadLine());
            Console.WriteLine("");

            if (precio >= 0) 
            break;

            Console.WriteLine("Precio invalido.");
            Console.WriteLine("");
        }

        Plan p = new Plan();
        p.TipoPlan = nombre;
        p.Precio   = precio;

        planes.Add(p);
    }

    static void VerPlanes()
    {
        Console.WriteLine("");

        if (planes.Count == 0)
        {
            Console.WriteLine("No hay planes registrados.");
            return;
        }

        Console.WriteLine("Lista de planes disponibles:");
        Console.WriteLine("");

        for (int i = 0; i < planes.Count; i++)
        {
            Console.WriteLine($"{i + 1}. Plan: {planes[i].TipoPlan} --- Precio: ${planes[i].Precio}");
        }  
    }

    static void VerSuscripciones()
    {
        Console.WriteLine("");

        if (suscripciones.Count == 0)
        {
            Console.WriteLine("No hay suscripciones registradas.");
            return;
        }

        Console.WriteLine("--- Suscripciones ---");

        foreach (Suscripcion s in suscripciones)
        {
            Console.WriteLine($"{s.Id}. Cliente: {s.Cliente.Nombre} --- DNI: {s.Cliente.Dni} --- Plan: {s.Plan.TipoPlan}");
        }
    }
}