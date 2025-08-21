using System;
using System.Reflection;

namespace DynamicInstance
{
    class Profile
    {
        public string Name { get; set; }
        public string Phone { get; set; }

        public void Print()
        {
            Console.WriteLine($"{Name}, {Phone}");
        }
    }
    
    class MainApp
    {
        static void Main(string[] args)
        {
            /*
            Type type = typeof(Profile); // 파라미터의 형식 정보를 불러옴
            Object profile = Activator.CreateInstance(type); // 입력 받은 Type의 인스턴스를 생성 및 반환

            PropertyInfo name = type.GetProperty("Name"); // 파라미터: 위에 클래스 속성명 찾아 해당 속성 정보를 담은 객체(PropertyInfo) 반환 
            PropertyInfo phone = type.GetProperty("Phone"); // 파라미터 인포 보면 애초에 반환 타입이 PropertyInfo임

            name.SetValue(profile, "박찬호", null); // (obj, value, index)
            phone.SetValue(profile, "997-5511", null); // (obj, value, index)

            Console.WriteLine($"{name.GetValue(profile, null)}"); // (obj, index)
            Console.WriteLine($"{phone.GetValue(profile, null)}"); // (obj, index)
            */

            Type type = typeof(Profile);
            Profile profile = (Profile)Activator.CreateInstance(type);
            profile.Name = "류현진";
            profile.Phone = "010-1111-2222";

            MethodInfo method = type.GetMethod("Print");

            method.Invoke(profile, null); // 호출: Invoke(호출할 메소드 담은 obj, 그 메소드에 인수)            
        }
    }
}