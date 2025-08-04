Solucion compuesta por :
SCN5.ReportsLibrary : libreria con los reportes compilada en netframework 4.8 .OJO no se puede cambiar ninguna metainformacion del ensamblado como nombre, version, namespace  

SCN5.ReportWindowsForm: app de ventana que muestra un reportViewer donde se muestra el reporte principal. Soulucion compilada en netframework 4.8

SCN5.ReportExporterConsoleApp: app de consola para probar la exportacion de los reportes a pdf. Estan cableados el paso de parametros de los reportes(codigo siscat y annofiscal)

NET8/SCN5.Reports: libreria de reportes linkeada a la original pero compilada en net8. 

NET8/ Html5IntegrationDemo: app web con un reporviewer para html5 . ejemplo de como usar el reportviewer pasandole el report como instancereport y los parametros. Compilada en net8. hace uso de la libreria de reportes compilada en net8


Cambiar la cadena de conexion en SCN5.ReportExporterConsoleApp ,SCN5.ReportWindowsForm y Html5IntegrationDemo

*****************OJO****************************************************
NO se puede cambiar la informacion del ensamblado de SCN5.ReportsLibrary (compilada en netframework 4.8) como nombre del ensamblado, version , name space etc. Esto es fundamental para que funcione la libreria compilada en net8 
Las imagenes de los reportes se setean por codigo .  Luego si se quiere cambiar una imagen de algun reporte hay que hacer:
1 incluir la imagen en Properties.Resources  
2 En el constructor del reporte asignarle la imagen al control. En todos los reportes hay ejemplo de como se hace