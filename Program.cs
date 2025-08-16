using SobrecargaFunciones.Clases;

Animal objAnimal = new Animal();

Animal objAnimal2 = new Animal("Nanami");

Animal objAnimal3 = new Animal("Nanami", "Perro");

Console.WriteLine("Imprimiendo datos del objeto 1: ");
objAnimal.Imprimir();
Console.WriteLine("Imprimiendo datos del objeto 2: ");
objAnimal2.Imprimir();
Console.WriteLine("Imprimiendo datos del objeto 3: ");
objAnimal3.Imprimir();

Console.WriteLine("--------------------------------------------------");
Console.WriteLine("--------------------------------------------------");
Perro objPerro = new Perro("Firulais", "Labrador", "Marrón");
Conejo objConejo = new Conejo("Bugs", "Conejo", "Blanco");
objPerro.imprimirPerro();
objPerro.caminar();
objConejo.imprimirConejo();
objConejo.caminar();

