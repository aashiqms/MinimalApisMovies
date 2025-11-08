- List all templates available for creation
dotnet new list

- Create a dotnet core web api with output directory MinimalAPISMovies
 dotnet new web -o MinimalAPISMovies


.csproj file indicates defines project definitions and nuget packages

## Nullable Usage
Is null can be assigned to a string or any other reference type. We use ? to denote it.

If we disable nullable in .csproj nullable reference error will not show. So it is not recommended.

## Implicit Usage

We need to using for inbuild classes if implicit using is disabled

## launchSettings.json

Configure what port we use and other launch settings

## appsettings.json
Configuration Providers using environment variables
We can configure database in production and development connection string

## Program Class

### builder

The first line is the builder.
This allows us to configure our web application.
This basically configures the main features of ASP.Net core.
For example how comes that we can use this app development JSON file and Appsettings file from our Net core application.
How come that just by saying builder configuration Getvalue last name, it knows that it has to come to either of these two files to get this value.

Well, simply because all of that configuration occurs here inside of this create builder method.

### Services Zone

In this zone we're going to define our services in ASP.Net core services are those classes that we can

use throughout our application by using dependency injection.

### Middlewares Zone
And what is a middleware Middlewares define the actions we want to execute every time an HTTP request is received by our application.
But let's see an example of a middleware here.

We have that if we get an HTTP get request into this URL that we have here, which is the route, what

we're going to do is the following, which is return the value of last name.

So this is an example of a middleware.

This is something that we're going to do in response to an HTTP request that our application receives.

Now Middlewares can do many things.

For example, they can populate user data or they can use cache for example.

```cs
var builder = WebApplication.CreateBuilder(args);

// Services Zone Begin

var lastName = builder.Configuration.GetValue<string>("lastName");

// Services Zone End

var app = builder.Build();

// Middleware Zone Begin

app.MapGet("/", () => lastName);


// Middleware Zone End

app.Run();

```

# Listing of Genres

We create a Genre Class inside Entities Folder and use it in a route

## Client Server Seperation
CORS - Cross Origin Resource Sharing

Note this is a browser security policy.

You will not have the same problem if you make an HTTP request from a mobile application, or from a web server in general. Additionally, the policy is applied at the origin level and not just at the domain level.

The reason why this one is different is because of the protocol https, which is different from the

one that we have here http.

My Domain.com http my Domain.com 1234.

## Enabling CORS in ASP.Net Core

Services are basically classes that we are going to be able to use throughout our application.

## Configuring CORS Configuration in Endpoints

We remember that middleware define the actions that we want to execute.

Each time an HTTP request is received by our application.

Middlewares are configured here in the program class, we remember that we define these middleware zone

```cs
app.UseCors();
```

### Applying a specific policy
```cs
app.MapGet("/genres", [EnableCors(policyName: "free")] () =>
{
    var genres = new List<Genre>()
    {
        new Genre
        {
            Id = 1,
            Name = "Drama"
        },
    };
    return genres;
});
```

## Caching
Another advantage is to avoid using the database to obtain the list of genres, which then allows us to use the database only for more necessary things.

There are different forms of cache in general.

* Server Side Cache

For example, if I save the list of genres in memory on the server, we would be talking about a server

* Client Side Cache

For example, instead of me saving the list of genres in memory, I can instruct the user's device to

save that list in memory for a certain time, and thus when the client needs said data, it can be consumed

locally without even having to use our web API.

## Output Cache

The idea is that we are going to save in memory the data that we want to serve from cache.

Although in the future we are going to see that we can use a service called Redis so that we don't save

that information in memory in our server, but in an independent server that's different from our application

```cs
builder.Services.AddOutputCache();

builder.Services.AddOutputCache();  

app.MapGet("/genres", [EnableCors(policyName: "free")] () =>
{
    var genres = new List<Genre>()
    {
        new Genre
        {
            Id = 1,
            Name = "Drama"
        },
        new Genre
        {
            Id = 2,
            Name = "Action"
        },
        new Genre
        {
            Id = 3,
            Name = "Comedy"
        }
    };
    return genres;
}).CacheOutput(c => c.Expire(TimeSpan.FromSeconds(30)));
```

## Installing Swagger Nuget

❯ dotnet add package Swashbuckle.AspNetCore

```cs
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen();

app.UseSwagger();
app.UseSwaggerUI();
```

## Introduction to Dapper
Communicating with database