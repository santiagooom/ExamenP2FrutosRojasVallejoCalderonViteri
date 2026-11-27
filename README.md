# Catálogo Mágico: Hechiceros y Reliquias

Examen Práctico Progreso 2 · Desarrollo Multiplataforma · UDLA
Docente: PhD (c). Luis Fernando Aguas Bucheli

## Integrantes
- Justin Frutos
- Xavier Rojas
- Juan Vallejo
- Anderson Calderon
- Santiago Viteri

## Ejecución en Visual Studio 2026
1. Abrir ExamenP2FrutosRojasVallejoCalderonViteri.sln.
2. Seleccionar Windows Machine y configuración Debug.
3. Presionar F5.
4. Tocar un personaje o reliquia y cerrar su alerta. Repetir con el mismo elemento.

Requiere .NET 10 y la carga de trabajo .NET MAUI. Para Android se necesita además su SDK y un dispositivo o emulador configurado. La ejecución verificada se documenta en el informe.

## Implementación
- MainPage.xaml: recursos cyan y blanco, título, Grid, ListView y TextCell.
- MainPage.xaml.cs: Producto (Name y Description), ocho elementos, ItemsSource y evento ItemTapped.
- DisplayAlertAsync muestra el nombre elegido y SelectedItem se limpia al cerrar.
- App.xaml.cs: tema claro y ventana inicial.

ListView y TextCell están marcados como obsoletos en MAUI 10; se conservan porque el examen los solicita expresamente. Las advertencias CS0618 son esperadas.

## Informe
[Descargar informe final](Informe_Grupo_3_Entrega.docx)

## Entrega del grupo
Repositorio: https://github.com/santiagooom/ExamenP2FrutosRojasVallejoCalderonViteri

Registrar los aportes reales de cada integrante con sus propias cuentas. No se atribuyen roles ni commits a integrantes que no los hayan realizado.
