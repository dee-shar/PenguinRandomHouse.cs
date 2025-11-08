# PenguinRandomHouse.cs
Web-API for www.penguinrandomhouse.biz the world's largest English-language general trade book publisher

## Example
```cs
using PenguinRandomHouseApi;

namespace Application
{
    internal class Program
    {
        static async Task Main()
        {
            var api = new PenguinRandomHouse();
            string authors = await api.GetAuthors();
            Console.WriteLine(authors);
        }
    }
}
```
