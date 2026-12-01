using System;
using System.Reflection;
using System.Text.RegularExpressions;
using Newtonsoft.Json.Serialization;

namespace Gnoss.DevTools.ViewMaker.Areas.Gnoss.DevTools.ViewMaker.Utilidades
{
    /// <summary>
    /// Resuelve los tipos indicados en '$type' ignorando la versión, la cultura y el token de clave pública de los ensamblados.
    /// La web puede ejecutarse con una versión de .NET distinta a la del compilador de vistas (p. ej. .NET 10 frente a .NET 8),
    /// y los nombres completos de ensamblado que serializa no se podrían cargar en este runtime.
    /// </summary>
    public class VersionTolerantSerializationBinder : DefaultSerializationBinder
    {
        public static readonly VersionTolerantSerializationBinder Instance = new VersionTolerantSerializationBinder();

        private static readonly Regex AssemblyDetailsRegex = new Regex(@",\s*(Version|Culture|PublicKeyToken)=[^,\]]*", RegexOptions.Compiled);

        public override Type BindToType(string assemblyName, string typeName)
        {
            string simpleAssemblyName = string.IsNullOrEmpty(assemblyName) ? assemblyName : new AssemblyName(assemblyName).Name;
            // Los argumentos de los tipos genéricos también incluyen el nombre completo de su ensamblado
            string simpleTypeName = AssemblyDetailsRegex.Replace(typeName, string.Empty);

            return base.BindToType(simpleAssemblyName, simpleTypeName);
        }
    }
}
