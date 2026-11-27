# PatientsFront

Este proyecto es la realización para la prueba técnica la cual consta de la creación de un formulario para crear un paciente, además de ello mostrarlo dentro de la página en la parte inferior del formulario para así generar una tabla con los pacientes creados
Teniendo en cuenta esta sección representa para el backend para poder implementarlo por medio de swagger

## Instalaciones

**se requiere tener en cuenta:**

* Cors:

```bash
builder.Services.AddCors(options =>
{
    options.AddPolicy(name: AngularCorsPolicy,
                      policy =>
                      {
                          policy.WithOrigins("http://localhost:4200")
                                .AllowAnyHeader()
                                .AllowAnyMethod();
                      });
});
```
* Swagger

```bash
 app.UseSwaggerUI(options =>
 {
     options.SwaggerEndpoint("/openapi/v1.json", "Patients API v1");
 });
```
* para correr el backend se puede tanto en el botón de iniciar o:

```bash
dotnet run
```


## Lista de pacientes creados

Al ser un método GET no se requiere parámetros para traer la información, lo siguiente es un ejemplo de cómo trae la información del paciente

```bash
[
  {
    "id": 0,
    "firstName": "string",
    "lastName": "string",
    "documentType": "string",
    "documentNumber": "string",
    "birthDate": "2026-11-27",
    "email": "string"
  }
]
```

## Información del paciente en prueba

Para la creación de pacientes dentro del backend ya que es un método POST se requiere por medio de un query lo siguiente para ser creado, teniendo en cuenta que no debe ser repetido el documento

```bash
{
  "id": 0,
  "firstName": "string",
  "lastName": "string",
  "documentType": "string",
  "documentNumber": "string",
  "birthDate": "2026-11-27",
  "email": "string"
}
```

## Errores generados

Se pueden encontrar errores como de que el documento está repetido o errores que afectan la falta de información obligatoria

```bash
El Paciente con ese documento ya existe

"status": 400,
  "errors": {
    "LastName": [
      "El apellido es obligatorio"
    ],
    "BirthDate": [
      "La fecha de nacimiento es obligatoria"
    ],
    "FirstName": [
      "El primer nombre es obligatorio"
    ],
    "DocumentType": [
      "El tipo de documento es obligatorio"
    ],
    "DocumentNumber": [
      "El número de documento es obligatorio",
      "El número de documento debe tener al menos 5 caracteres"
    ]
```
