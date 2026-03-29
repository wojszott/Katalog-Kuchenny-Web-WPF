using System.Reflection;
using Szott.KatalogKuchenny.Interfaces;

namespace Szott.KatalogKuchenny.BLC
{
    public class BLC
    {
        public IDAO Dao { get; }

        public BLC(string libraryPath)
        {
            string fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, libraryPath);
            Assembly assembly = Assembly.LoadFrom(fullPath);

            var type = assembly.GetTypes()
            .FirstOrDefault(t => typeof(IDAO).IsAssignableFrom(t) && !t.IsInterface);

            if (type != null)
            {
                Dao = (IDAO)Activator.CreateInstance(type);
            }
            else
            {
                throw new Exception("Nie znaleziono implementacji IDAO w bibliotece.");
            }
        }
    }
}
