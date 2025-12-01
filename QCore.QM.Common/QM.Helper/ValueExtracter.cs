using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.Json.Nodes;
using System.Threading.Tasks;

namespace QCore.QM.Common.QM.Helper
{
    public static class ValueExtracter
    {
        private class Property
        {
            public required string PropertyName { get; set; }
            public required object Val { get; set; }
        }

        public static string ExtractValuesAsString<T>(this T val)
        {
            var properties = ExtractProperties(val);

            if (properties.Count == 0)
            {
                return "No properties found";
            }

            string propertyString = "";
            foreach (var p in properties)
            {
                if (!string.IsNullOrEmpty(propertyString))
                {
                    propertyString += "\r\n";
                }

                propertyString += $"{p.PropertyName}: {p.Val}";
            }

            return propertyString;
        }

        private static List<Property> ExtractProperties<T>(this T val)
        {
            var propertyList = new List<Property>();
            var type = val.GetType();

            if (type.IsPrimitive && TypeDescriptor.GetConverter(type).CanConvertFrom(typeof(string)))
            {
                //Goes here if T is a primitive only
                var p = new Property
                {
                    PropertyName = "Value",
                    Val = val.ToString(),
                };
                propertyList.Add(p);
                return propertyList;
            }

            var properties = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);
            foreach (var property in properties)
            {
               
                if (property.GetIndexParameters().Length > 0)
                {
                    continue;
                }

               
                Type propertyType = property.PropertyType;

                Property p;
                if (propertyType.IsGenericType && propertyType.GetGenericTypeDefinition() == typeof(IReadOnlyCollection<>)
                    || (propertyType.IsClass && propertyType != typeof(string)))
                {
                    //Property is a list or class of some kind
                    p = new Property
                    {
                        PropertyName = property.Name,
                        Val = Newtonsoft.Json.JsonConvert.SerializeObject(property.GetValue(val)),
                    };
                }
                else
                {
                    p = new Property
                    {
                        PropertyName = property.Name,
                        Val = property.GetValue(val),
                    };
                }
                propertyList.Add(p);
            }
            return propertyList;
        }
    }

    public static class Comparision
    {
        private class Variance
        {
            public required string PropertyName { get; set; }
            public required object ValA { get; set; }
            public required object ValB { get; set; }
        }
        public static string Compare<T>(this T val1, T val2)
        {
            var variances = GetVariances(val1, val2);

            if (variances.Count == 0)
            {
                return "No changes made";
            }

            string changes = "";
            foreach (var v in variances)
            {
                if (!string.IsNullOrEmpty(changes))
                {
                    changes += "\r\n";
                }

                changes += $"{v.PropertyName}: {v.ValA} -> {v.ValB}";
            }

            return changes;
        }

        private static List<Variance> GetVariances<T>(this T val1, T val2)
        {
            var variances = new List<Variance>();
            var type = val1.GetType();

            if (type.IsPrimitive && TypeDescriptor.GetConverter(type).CanConvertFrom(typeof(string)))
            {
                //Goes here if T is a primitive only
                var v = new Variance
                {
                    PropertyName = "Value",
                    ValA = val1.ToString(),
                    ValB = val2.ToString()
                };

                if (
                    (v.ValA == null && v.ValB != null)
                    ||
                    (v.ValA != null && v.ValB == null)
                )
                {
                    variances.Add(v);
                }
                else if (!v.ValA.Equals(v.ValB))
                {
                    variances.Add(v);
                }
                return variances;
            }

            //Goes here if T is a class or other defined objects
            var properties = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);
            foreach (var property in properties)
            {
                
                if (property.GetIndexParameters().Length > 0)
                {
                    continue;
                }

                Type propertyType = property.PropertyType;
                var propertyA = property.GetValue(val1);
                var propertyB = property.GetValue(val2);

                Variance v;
                if (propertyType.IsGenericType && propertyType.GetGenericTypeDefinition() == typeof(IReadOnlyCollection<>)
                    || (propertyType.IsClass && propertyType != typeof(string)))
                {
                    //Property is a list or class of some kind
                    v = new Variance
                    {
                        PropertyName = property.Name,
                        ValA = Newtonsoft.Json.JsonConvert.SerializeObject(propertyA),
                        ValB = Newtonsoft.Json.JsonConvert.SerializeObject(propertyB),
                    };
                }
                else
                {
                    v = new Variance
                    {
                        PropertyName = property.Name,
                        ValA = propertyA,
                        ValB = propertyB,
                    };
                }

                if (v.ValA == null && v.ValB == null)
                {
                    continue;
                }
                if (
                    (v.ValA == null && v.ValB != null)
                    ||
                    (v.ValA != null && v.ValB == null)
                )
                {
                    variances.Add(v);
                    continue;
                }
                if (!v.ValA.Equals(v.ValB))
                {
                    variances.Add(v);
                }
            }
            return variances;
        }
    }
}