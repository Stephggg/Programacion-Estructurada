#include <iostream>

using namespace std;

int main() {
    int numEstudiantes, numMaterias;

    // Solicitar el número de estudiantes y materias
    cout << "Ingrese el numero de estudiantes: ";
    cin >> numEstudiantes;
    cout << "Ingrese el numero de materias: ";
    cin >> numMaterias;

    // Crear arreglos dinámicos para almacenar nombres y calificaciones
    string estudiantes[numEstudiantes];
    int calificaciones[numEstudiantes][numMaterias];

    // Solicitar los nombres de los estudiantes
    for (int i = 0; i < numEstudiantes; ++i) {
        cout << "Ingrese el nombre del Estudiante " << i + 1 << ": ";
        cin >> estudiantes[i];
    }

    // Solicitar las calificaciones
    for (int i = 0; i < numEstudiantes; ++i) {
        cout << "Ingrese las calificaciones para " << estudiantes[i] << ":" << endl;
        for (int j = 0; j < numMaterias; ++j) {
            cout << "Clase " << j + 1 << ": ";
            cin >> calificaciones[i][j];
        }
    }

    // Calcular y mostrar el promedio para cada estudiante
    cout << "\nTabla de Calificaciones:\n";
    cout << "---------------------------------\n";
    cout << "Estudiante\tPromedio" << endl;
    cout << "---------------------------------\n";

    for (int i = 0; i < numEstudiantes; ++i) {
        int suma = 0;
        for (int j = 0; j < numMaterias; ++j) {
            suma += calificaciones[i][j];
        }
        float promedio = static_cast<float>(suma) / numMaterias;
        cout << estudiantes[i] << "\t\t" << promedio << endl;
    }

    return 0;
}
