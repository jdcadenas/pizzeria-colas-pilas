#RESPUESTAS

1) ¿Por qué un sistema de delivery usa Queue para los pedidos pero Stack para la bitácora? ¿Qué problema operativo surgiría si invertimos las estructuras?

R) Se utliza Queue en el sistema de delivery porque los clientes llaman y sus pedidos se registran, por norma de la casa, se preparan y entregan estrictamente por orden de llegada y en la bitacora se utiliza stack porque cada acción del operador se registra, si hay un error, el botón "Deshacer" revierte la última acción realizada,
si se invierte la estructura, atenderías al último cliente primero y deshacerías el primer registro del día


2)¿Por qué es obligatorio verificar Count == 0 antes de Dequeue() o Pop()? ¿Qué ocurre en ejecución si se omite esta validación?

R)Es olbligatorio porque si o si necesita extraer un elemento que exista, si la validacion se omite no podra poner ningun elemento


3)En el método Deshacer, ¿por qué es necesario analizar el texto con .StartsWith() antes de revertir? ¿Qué error de estado evitaría esto?

R) Es necesario analizar el texto con .StrarWith() para saber que revertir, evitaria que revierta pedidos que no deberia revertir 


4)¿Qué ventaja tiene entregar mediante Fork + Pull Request en lugar de un archivo comprimido? ¿Cómo facilita la evaluación, la trazabilidad y la retroalimentación?

R)La ventaja es que permite ver los cambios y los ususarios que hicieron un cambio en el proyecto y es una forma mas facil de trabajar sin tener que estar descargando archivos comprimidos
y el fork funciona como una copia del proyecto hasta el momento en el que lo entregamos, facilita mucho la retroalimentacion ya que un profesor, companero u otro usuario puede dejar sus comentarios para informar sobre lo que ha hecho o ayudarlo a arreglar problemas