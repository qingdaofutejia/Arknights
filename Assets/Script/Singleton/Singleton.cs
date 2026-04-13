using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
/// <summary>
/// 不继承自Mono的单例基类
/// </summary>
public  class Singleton<T> where T :class
{
    private static T instance;
    public static T Instance
    {
        get
        {
            if (instance == null)
            {
                //通过反射调用无参构造
                Type type = typeof(T);
                //需要获取私有的无参构造
                ConstructorInfo constructorInfo = type.GetConstructor(
                   BindingFlags.NonPublic|BindingFlags.Instance,
                   null,
                   new Type[] { },
                   null);
               instance = constructorInfo?.Invoke(new object[] { }) as T;
            }
            return instance;
        }
    }
}
