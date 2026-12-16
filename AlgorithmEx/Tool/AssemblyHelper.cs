using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace AlgorithmEx.Tool
{
    public class AssemblyHelper
    {
        public static T GetChild<T>(string dbType)
        {
			try
			{
                var temp1 = AppDomain.CurrentDomain.GetAssemblies().ToArray();
                Type tempType = typeof(T);
                for (int i = 0; i < temp1.Length; i++)
                {
                    try
                    {
                        var types = temp1[i].GetTypes().Where(item =>
                              item.IsSubclassOf(typeof(T))).ToList();
                        if (types.Count > 0)
                        {
                            Type type = types.FirstOrDefault(o => o.Name.Contains(dbType));

                            if (type != null)
                                return (T)Activator.CreateInstance(type);
                            else
                            {
                                tempType = types[0];
                                continue;
                            }

                            //if (dbType == null|| types.FirstOrDefault(o => o.Name.Contains(dbType))==null)
                            //    type = types[0];
                            //else
                            //    type = types.FirstOrDefault(o => o.Name.Contains(dbType));

                        }
                    }
                    catch (Exception)
                    {
                        continue;
                    }
                }
                return (T)Activator.CreateInstance(tempType);
            }
            catch (Exception ex)
            {
                if (ex is System.Reflection.ReflectionTypeLoadException)
                {
                    Console.WriteLine(ex.Message);
                    var typeLoadException = ex as ReflectionTypeLoadException;
                    var loaderExceptions = typeLoadException.LoaderExceptions;
                }
                return default(T);
            }
            

            //return default(T);
            //        var types = AppDomain
            //.CurrentDomain
            //.GetAssemblies()
            //.SelectMany(item =>
            //    item.GetTypes()
            //    )
            //    .Where(item =>
            //        item.IsSubclassOf(typeof(T))
            //        )
            //        .Select(type =>
            //            (T)Activator.CreateInstance(type)
            //            )
            //            .ToList();

            //if (types.Count > 0)
            //{
            //    if (dbType == null)
            //        return types[0];//类型转换并返回
            //    else
            //        return types.FirstOrDefault(o => o.ToString().Contains( dbType));
            //}

            //else
            //    return default(T);

        }

    }
}
