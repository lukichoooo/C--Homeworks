using FileHandlerSystem;

class MainClass
{
    public static void Main(string[] args)
    {
        IFurnitureFactory victorianFurnitureFactory = new VictorianFurnitureFactory();
        IChair chair = victorianFurnitureFactory.CreateChair();
        ITable table = victorianFurnitureFactory.CreateTable();
        ISofa sofa = victorianFurnitureFactory.CreateSofa();
        chair.sitOn();
        table.sitAt();
        sofa.sitOn();

        IFurnitureFactory modernFurnitureFactory = new ModernFurnitureFactory();
        chair = modernFurnitureFactory.CreateChair();
        table = modernFurnitureFactory.CreateTable();
        sofa = victorianFurnitureFactory.CreateSofa();
        chair.sitOn();
        table.sitAt();
        sofa.sitOn();


        IDifferenciateActors differenciateActors = new DifferenciateActorsImpl();
        IActor realActor = new RealActor();
        IActor fakeActor = new FakeActor();
        Console.WriteLine(differenciateActors.isRealActor(realActor));
        realActor.Act();
        Console.WriteLine(differenciateActors.isRealActor(fakeActor));
        fakeActor.Act();


        IReportGeneratorFacade generatorFacade = new ReportGeneratorFacade();
        generatorFacade.GenerateHtmlReport();
        generatorFacade.GeneratePdfReport();

        FileHandlerFacade fileHandlerFacade = new FileHandlerFacade();
        // fileHandlerFacade.HandleFile("file1.txt");
        // fileHandlerFacade.HandleFile("file2.json");
        // fileHandlerFacade.HandleFile("file3.zip");

    }
}