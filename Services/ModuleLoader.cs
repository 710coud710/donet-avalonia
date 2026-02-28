using Auto.Modules;
using System.Reflection;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Auto.Services;

public class ModuleLoader
{
    private readonly Dictionary<string, Type> _moduleTypes = new();

    public ModuleLoader()
    {
        LoadModules();
    }

    private void LoadModules()
    {
        var assembly = Assembly.GetExecutingAssembly();
        var moduleTypes = assembly.GetTypes()
            .Where(t => typeof(ITestStep).IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract);

        foreach (var type in moduleTypes)
        {
            var instance = Activator.CreateInstance(type) as ITestStep;
            if (instance != null)
            {
                _moduleTypes[type.Name] = type;
            }
        }
    }

    public ITestStep? CreateModule(string moduleType)
    {
        if (_moduleTypes.TryGetValue(moduleType, out var type))
        {
            return Activator.CreateInstance(type) as ITestStep;
        }
        return null;
    }

    public List<string> GetAvailableModules()
    {
        return _moduleTypes.Keys.ToList();
    }
}
