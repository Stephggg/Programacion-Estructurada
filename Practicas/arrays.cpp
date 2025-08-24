#include <iostream>
using namespace std;

int imprimirNumerosPar();
int imprimirNumerosImpar();

int main()
{
imprimirNumerosPar();
cout << endl;
imprimirNumerosImpar();

    return 0;
}

int imprimirNumerosPar(){
    cout << "Muestra los numeros pares del 1 al 100" << endl;
    for (int i = 0; i <= 100; i++)
    {
        if (i % 2 ==0)
        {
            cout << i << endl;
        }
    } 
    return 0;
}

int imprimirNumerosImpar(){
    cout << "Muestra los numeros impares del 1 al 100" << endl;
    for (int i = 0; i <= 100; i++)
    {
        if (i % 2 !=0)
        {
            cout << i << endl;
        }
    }  
    return 0;
}