using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP02
{
    internal struct Person
    {
        private string[] names;
        private int[] ages;
        private int size;
        public int Size { get { return size; } }
        public Person (int size)
        {
            this.size= size;
            this.ages = new int[size];
            this.names = new string[size];
        }

  public void Add( int index ,string name ,int newAge)
        {
            if(names is not null && ages is not null && index < size && index >= 0)
            {
                names[index] = name;
                ages[index] = newAge;
            }


        }
        public int this[string name]
        {
            get
            {
                if(names is not null && ages is not null)
                {
                    for(int i =0;i< size; i++)
                    {
                        if (names[i] == name)
                            return ages[i];
                    }
                }
                return -1;
            }
            set
            {
                if (names is not null && ages is not null)
                {
                    for (int i = 0; i < size; i++)
                    {
                        if (names[i] == name)
                            ages[i] = value;
                    }
                }
            }
            } 
            public string this[int index]
        {
            get
            {
                if(names is null || ages is null || index >= size || index < 0)
               

                    return "wrong";
                return $" index: {index} ,names: {names[index]},ages:{ages[index]}";
                
            }
        }
        }
    }

