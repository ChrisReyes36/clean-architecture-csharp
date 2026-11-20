using Data;
using Domain;
using Microsoft.EntityFrameworkCore;

StreamerDbContext dbContext = new();

await MultipleEntitiesQuery();
//await AddNewDirectorWithVideo();
//await AddNewActorWithVideo();
//await AddNewStreamerWithVideoId();
//await AddNewStreamerWithVideo();
//await TrackingAndNoTracking();
//await QueryLinq();
//await QueryMethods();
//await QueryFilter();
//QueryStreaming();
//await AddNewRecords();

Console.WriteLine("Presione cualquier tecla para terminar el programa");
Console.ReadKey();

async Task MultipleEntitiesQuery()
{
    //var videoWithActores = await dbContext.Videos!.Include(video => video.Actors).FirstOrDefaultAsync((video => video.Id == 1));
    //var actor = await dbContext.Actors!.Select(a => a.Name).ToListAsync();
    var videoWithDirector = await dbContext.Videos!
        .Where(v => v.Director != null)
        .Include(v => v.Director)
        .Select(v =>
            new {
                Director_Nombre_Completo = $"{v.Director!.Name} {v.Director!.Lastname}",
                Movie = v.Name
            }
        )
        .ToListAsync();

    foreach (var pelicula in videoWithDirector)
    {
        Console.WriteLine($"{pelicula.Movie} - {pelicula.Director_Nombre_Completo}");
    }
}

async Task AddNewDirectorWithVideo()
{
    var director = new Director()
    {
        Name = "Lorenzo",
        Lastname = "Basteri",
        VideoId = 1
    };

    await dbContext.AddAsync(director);
    await dbContext.SaveChangesAsync();
}

async Task AddNewActorWithVideo()
{
    var actor = new Actor()
    {
        Name = "Brad",
        Lastname = "Pitt"
    };

    await dbContext.AddAsync(actor);
    await dbContext.SaveChangesAsync();

    var videoActor = new VideoActor()
    {
        ActorId = actor.Id,
        VideoId = 1
    };

    await dbContext.AddAsync(videoActor);
    await dbContext.SaveChangesAsync();
}

async Task AddNewStreamerWithVideoId()
{
    var batmanForever = new Video
    {
        Name = "Batman Forever",
        StreamerId = 4,
    };

    await dbContext.AddAsync(batmanForever);
    await dbContext.SaveChangesAsync();
}

async Task AddNewStreamerWithVideo()
{
    var pantaya = new Streamer
    {
        Name = "Pantaya"
    };

    var hungerGames = new Video
    {
        Name = "Hunger Games",
        Streamer = pantaya,
    };

    await dbContext.AddAsync(hungerGames);
    await dbContext.SaveChangesAsync();
}

async Task TrackingAndNoTracking()
{
    var streamerWithTracking = await dbContext.Streamers!.FirstOrDefaultAsync(s => s.Id == 1); // Editar o modificar.
    var streamerWithNoTracking = await dbContext.Streamers!.AsNoTracking().FirstOrDefaultAsync(s => s.Id == 2); // AsNoTracking no se puede utilizar cuando se usa un FindAsync, se utiliza en bases de datos con gran demanda cuando no es necesario actualizar o editar algún registro y libera la memoria.

    streamerWithTracking!.Name = "Netflix ES";
    streamerWithNoTracking!.Name = "Amazon Plus";

    await dbContext.SaveChangesAsync();
}

async Task QueryLinq()
{
    Console.WriteLine("Ingrese el servicio de streaming:");
    var streamerName = Console.ReadLine();

    var sreamers = await (from s in dbContext.Streamers where EF.Functions.Like(s.Name, $"%{streamerName}%") select s).ToListAsync();

    foreach (var streamer in sreamers)
    {
        Console.WriteLine($"{streamer.Id} - {streamer.Name}");
    }
}

async Task QueryMethods()
{
    var streamer = dbContext.Streamers!;

    var firstAsync = await streamer.Where(streamer => streamer.Name!.Contains('a')).FirstAsync(); // Lanza error si es null
    var firstOrDefaultAsync = await streamer.Where(streamer => streamer.Name!.Contains('a')).FirstOrDefaultAsync(); // Devuelve un valor null en dado caso no haya registro
    var firstOrDefaultAsync_v2 = await streamer.FirstOrDefaultAsync(streamer => streamer.Name!.Contains('a'));

    var singleAsync = await streamer.Where(streamer => streamer.Id.Equals(1)).SingleAsync(); // Reconoce si es una colección y lanza un error
    var singleOrDefaultAsync = await streamer.Where(streamer => streamer.Id.Equals(1)).SingleOrDefaultAsync(); // Devuelve null en dado caso no hay registro

    var result = await streamer.FindAsync(1);
}

async Task QueryFilter()
{
    Console.WriteLine("Ingrese una compania de streaming:");
    var streamingName = Console.ReadLine();
    var streamers = await dbContext.Streamers!.Where(stramer => stramer.Name!.Equals(streamingName)).ToListAsync();
    foreach (var streamer in streamers)
    {
        Console.WriteLine($"{streamer.Id} - {streamer.Name}");
    }

    //var streamerPartialResults = await dbContext.Streamers!.Where(streamer => streamer.Name!.Contains(streamingName!)).ToListAsync();
    var streamerPartialResults = await dbContext.Streamers!.Where(streamer => EF.Functions.Like(streamer.Name, $"%{streamingName}%")).ToListAsync();
    foreach (var streamer in streamerPartialResults)
    {
        Console.WriteLine($"{streamer.Id} - {streamer.Name}");
    }
}

void QueryStreaming()
{
    var streamers = dbContext.Streamers!.ToList();
    foreach (var streamer in streamers)
    {
        Console.WriteLine($"{streamer.Id} - {streamer.Name}");
    }
}

async Task AddNewRecords()
{
    Streamer streamer = new()
    {
        Name = "Disney",
        Url = "https://www.disney.com"
    };

    dbContext!.Streamers!.Add(streamer);
    await dbContext.SaveChangesAsync();

    var movies = new List<Video>
    {
        new() {
            Name = "Cenicienta",
            StreamerId = streamer.Id
        },
        new()
        {
            Name = "1001 Dalmatas",
            StreamerId = streamer.Id
        },
        new()
        {
            Name = "Moana",
            StreamerId = streamer.Id
        },
        new()
        {
            Name = "Enredados",
            StreamerId = streamer.Id
        }
    };

    await dbContext.AddRangeAsync(movies);
    await dbContext.SaveChangesAsync();
}
