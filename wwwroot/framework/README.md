# Framework CSS - Sistema de Gestión de ID

## Descripción General

Este framework CSS es un conjunto organizado de estilos que proporcionan la base visual para la aplicación Blazor de **Sistema de Gestión de ID**. El framework complementa Bootstrap y proporciona estilos personalizados para componentes específicos del sistema.

---

## ?? Tabla de Contenidos

1. [Estructura del Framework](#estructura-del-framework)
2. [Convenciones de Clases](#convenciones-de-clases)
3. [Breakpoints Responsivos](#breakpoints-responsivos)
4. [Módulos Disponibles](#módulos-disponibles)
5. [Cómo Usar](#cómo-usar)
6. [Paleta de Colores](#paleta-de-colores)
7. [Archivos CSS](#archivos-css)
8. [Clases Bootstrap Utilizadas](#clases-bootstrap-utilizadas)
9. [Ejemplos Prácticos](#ejemplos-prácticos)

---

## ??? Estructura del Framework

El framework está organizado en **5 categorías principales**:

```
wwwroot/framework/
??? base/                          # Estilos fundamentales
?   ??? accessibility.css          # Accesibilidad y navegación por teclado
??? layout/                        # Estructura de página
?   ??? app-layout.css            # Layout principal
?   ??? sidebar.css               # Barra lateral y menú
??? components/                    # Componentes reutilizables
?   ??? navbar.css                # Barra de navegación superior
?   ??? topbar.css                # Barra superior (botones, usuario)
?   ??? error-panel.css           # Panel de errores
??? utilities/                     # Clases de utilidad
?   ??? colors.css                # Variables de color
?   ??? shadows.css               # Sombras
?   ??? display.css               # Display utilities
?   ??? sizes.css                 # Tamaños
??? modules/                       # Módulos específicos del proyecto
?   ??? document-manager.css      # Gestor de documentos
?   ??? filters.css               # Panel de filtros
?   ??? results.css               # Tabla de resultados
?   ??? animations.css            # Animaciones y efectos
??? framework.css                 # Archivo principal (importa todo)
```

### Importancia de cada categoría:

| Categoría | Propósito | Uso |
|-----------|-----------|-----|
| **BASE** | Estilos fundamentales del sistema | Estilos generales, variables CSS, accesibilidad |
| **LAYOUT** | Estructura principal de la página | Define cómo se organiza el contenido |
| **COMPONENTS** | Componentes reutilizables de UI | Barras, menús, paneles de error |
| **UTILITIES** | Clases auxiliares | Colores, sombras, espaciados |
| **MODULES** | Módulos específicos del proyecto | Gestor de documentos, filtros, tablas |

---

## ?? Convenciones de Clases

Todas las clases del framework siguen convenciones estrictas para evitar conflictos y mantener consistencia:

### Prefijo: `.app-`

Todas las clases comienzan con `.app-` para evitar conflictos con Bootstrap u otros frameworks:

```css
/* ? CORRECTO */
.app-pagina { }
.app-barra-lateral { }
.app-boton-agregar { }

/* ? INCORRECTO */
.pagina { }
.sidebar { }
.btn-add { }
```

### Nomenclatura: kebab-case

Se usa kebab-case (palabras separadas por guion) para todos los nombres:

```css
/* ? CORRECTO */
.app-contenedor-barra { }
.app-encabezado-panel { }

/* ? INCORRECTO */
.appContenedorBarra { }
.app_encabezado_panel { }
```

### Estructura de nombres:

```
.app-[area]-[componente]-[variante]

Ejemplos:
.app-panel-filtros              # Panel para filtros
.app-boton-agregar              # Botón para agregar
.app-barra-lateral              # Barra lateral
.app-item-menu                  # Item del menú
```

---

## ?? Breakpoints Responsivos

El framework utiliza un enfoque **mobile-first** con dos breakpoints principales:

### Breakpoints:

| Nombre | Ancho | Dispositivo | Uso |
|--------|-------|-------------|-----|
| **Móvil** | < 641px | Teléfonos, pequeños tablets | Base, estructura vertical |
| **Tablet** | 641px - 1099px | Tablets medianos | Transición a 2 columnas |
| **Desktop** | ? 1100px | Escritorios, laptops | Interfaz completa |

### Sintaxis de Media Queries:

```css
/* Base móvil (no necesita media query) */
.app-elemento {
    padding: 1rem;
}

/* Ajustes para tablet */
@media (min-width: 641px) {
    .app-elemento {
        padding: 1.5rem;
    }
}

/* Ajustes para desktop */
@media (min-width: 1100px) {
    .app-elemento {
        padding: 2rem;
    }
}
```

---

## ?? Módulos Disponibles

### 1. **Framework Principal** (`framework.css`)

Archivo de entrada que importa todos los módulos. Se importa una sola vez en `App.razor`.

```html
<!-- En App.razor -->
<link rel="stylesheet" href="framework/framework.css" />
```

### 2. **Layout** (`layout/`)

Organiza la estructura general de la página.

#### `app-layout.css`
- **Propósito**: Define la disposición principal de la página
- **Clases principales**: `.app-pagina`, `.app-principal`, `.app-contenido`
- **Uso**: Se aplica automáticamente en `MainLayout.razor`

```html
<!-- MainLayout.razor -->
<div class="app-pagina">
    <div class="app-barra-lateral">
        <NavMenu />
    </div>
    <main class="app-principal">
        <TopRow />
        <article class="app-contenido">
            @Body
        </article>
    </main>
</div>
```

#### `sidebar.css`
- **Propósito**: Estilos de la barra lateral y menú de navegación
- **Clases principales**: `.app-barra-lateral`, `.app-menu-navegacion`, `.app-item-menu`
- **Responsive**: Menú hamburguesa en móvil, menú fijo en desktop

### 3. **Components** (`components/`)

Componentes reutilizables de la interfaz.

#### `topbar.css`
- **Propósito**: Barra superior con botones y usuario
- **Clases principales**: `.app-barra-superior`, `.app-btn-agregar`, `.app-usuario-box`, `.app-btn-salir`
- **Componente Blazor**: `TopRow.razor`

#### `navbar.css`
- **Propósito**: Barra de navegación superior (opcional)
- **Clases principales**: `.app-barra-navegacion`, `.app-logo`
- **Iconos**: SVG incrustados

#### `error-panel.css`
- **Propósito**: Panel de errores de Blazor
- **ID**: `#app-error-blazor`
- **Ubicación**: `App.razor`

### 4. **Modules** (`modules/`)

Módulos específicos de la aplicación.

#### `document-manager.css`
- **Propósito**: Contenedor principal del gestor de documentos
- **Clases principales**: `.app-gestor-documentos`, `.app-seccion-resultados`
- **Página**: `Home.razor`

#### `filters.css`
- **Propósito**: Panel de filtros para búsqueda
- **Clases principales**: `.app-panel-filtros`, `.app-encabezado-panel`, `.app-cuerpo-panel`
- **Responsive**: Campos en fila en desktop, en columnas en móvil

#### `results.css`
- **Propósito**: Tabla de resultados
- **Clases principales**: `.table`, `.badge`, `.btn-sm`
- **Integración**: Usa clases de Bootstrap

#### `animations.css`
- **Propósito**: Animaciones y efectos visuales
- **Animaciones**: Fade-in + slide-up en componentes
- **Scrollbar**: Personalizada para WebKit

### 5. **Utilities** (`utilities/`)

Clases de utilidad que pueden estar vacías o contener variables CSS.

- `colors.css`: Variables CSS de colores
- `shadows.css`: Variables CSS de sombras
- `display.css`: Utilities de display
- `sizes.css`: Utilities de tamaños

---

## ?? Paleta de Colores

### Colores Principales:

| Nombre | Código | Uso |
|--------|--------|-----|
| **Azul Oscuro** | `#002B5C` | Barra de navegación (abajo) |
| **Azul Medio** | `#2547BA` | Barra de navegación (arriba) |
| **Azul Claro** | `#10266B` | Barra lateral (arriba) |
| **Azul Pastel** | `#a7c7ff` | Botón "Agregar" |
| **Gris Claro** | `#f7f7f7` | Barra superior |
| **Amarillo Pastel** | `#ffe6a7` | Box de usuario |
| **Rojo Pastel** | `#ffb3b3` | Botón "Cerrar sesión" |
| **Gris Texto** | `#d7d7d7` | Texto desactivado en menú |

### Variables CSS (CSS Custom Properties):

```css
/* Usar en los archivos utilities/colors.css */
:root {
    --primary-color: #2547BA;
    --secondary-color: #6c757d;
    --shadow-sm: 0 -1px 2px rgba(0, 0, 0, 0.2);
}

/* Uso en componentes */
.app-elemento {
    background: var(--primary-color);
    box-shadow: var(--shadow-sm);
}
```

---

## ?? Cómo Usar

### 1. Importación en App.razor

El framework se importa una sola vez en el archivo `App.razor`:

```html
<!-- App.razor -->
<head>
    <!-- ... otros links ... -->
    <link rel="stylesheet" href="bootstrap/bootstrap.min.css" />
    <link rel="stylesheet" href="framework/framework.css" />
    <link rel="stylesheet" href="SistemaGestionID.styles.css" />
</head>
```

### 2. Uso en Componentes

En componentes Razor, simplemente aplica las clases del framework:

```razor
<!-- Home.razor -->
<div class="app-gestor-documentos">
    <div class="app-panel-filtros">
        <div class="app-encabezado-panel">
            <h5>Filtros de Búsqueda</h5>
        </div>
        <div class="app-cuerpo-panel">
            <!-- Contenido -->
        </div>
    </div>
</div>
```

### 3. Combinación con Bootstrap

El framework complementa Bootstrap, no lo reemplaza. Puedes usar ambos:

```html
<!-- Estructura del framework + estilos Bootstrap -->
<div class="app-panel-filtros">
    <div class="row g-3">
        <div class="col-lg-3 col-md-6">
            <label class="form-label">Campo</label>
            <input class="form-control" type="text" />
        </div>
    </div>
</div>
```

### 4. Creación de Nuevas Clases

Cuando necesites crear nuevas clases:

```css
/* ? Sigue las convenciones */
.app-mi-nuevo-componente {
    /* Estilos */
}

.app-mi-nuevo-componente--variante {
    /* Variante del componente */
}

/* ? Evita */
.miNuevoComponente { }
.mi_nuevo_componente { }
```

---

## ?? Archivos CSS

### Vista Rápida de Archivos:

```
framework.css                      # PUNTO DE ENTRADA
?
??? base/
?   ??? accessibility.css         # Focus, outline
??? layout/
?   ??? app-layout.css           # Estructura principal
?   ??? sidebar.css              # Menú lateral
??? components/
?   ??? navbar.css               # Barra superior (opcional)
?   ??? topbar.css               # Botones, usuario
?   ??? error-panel.css          # Panel de errores
??? utilities/
?   ??? colors.css               # Variables de color
?   ??? shadows.css              # Variables de sombra
?   ??? display.css              # Display utilities
?   ??? sizes.css                # Tamaños
??? modules/
    ??? document-manager.css     # Contenedor principal
    ??? filters.css              # Panel de filtros
    ??? results.css              # Tabla de resultados
    ??? animations.css           # Animaciones
```

---

## ??? Clases Bootstrap Utilizadas

Este framework utiliza múltiples clases de Bootstrap para construcción y estilo de componentes. A continuación, se detalla dónde se usan:

### ?? Sistema de Grid (Flexbox)

| Clase Bootstrap | Módulo | Componente | Propósito |
|-----------------|--------|-----------|----------|
| `.row` | `filters.css` | Panel de Filtros | Contenedor flexible para campos de filtro |
| `.col-lg-3` | `filters.css` | Panel de Filtros | Campo de filtro en desktop (25% width) |
| `.col-md-6` | `filters.css` | Panel de Filtros | Campo de filtro en tablet (50% width) |
| `.g-3` | `filters.css` | Panel de Filtros | Gap/espaciado de 1rem entre columnas |

**Ubicación en código:**
```html
<!-- Home.razor -->
<div class="app-cuerpo-panel">
    <div class="row g-3">                          <!-- row + g-3 -->
        <div class="col-lg-3 col-md-6">           <!-- col-lg-3 + col-md-6 -->
            <label class="form-label">Fecha</label>
            <InputText class="form-control" type="date"/>
        </div>
    </div>
</div>
```

---

### ?? Formularios

| Clase Bootstrap | Módulo | Componente | Propósito |
|-----------------|--------|-----------|----------|
| `.form-label` | `filters.css` | Panel de Filtros | Etiqueta de campo de formulario |
| `.form-control` | `filters.css` | Panel de Filtros | Input de texto, date, etc. |
| `.form-select` | `filters.css` | Panel de Filtros | Dropdown/select de opciones |

**Ubicación en código:**
```html
<!-- Home.razor - Panel de Filtros -->
<label class="form-label">Descripción</label>         <!-- form-label -->
<InputText @bind-Value="filtro" class="form-control"/>  <!-- form-control -->

<select class="form-select">                          <!-- form-select -->
    <option>Opción 1</option>
</select>
```

**Overrides en `filters.css`:**
```css
.form-label {
    font-size: 0.80rem;
    margin-bottom: 4px;
}

.form-control, .form-select {
    padding: 6px 10px;
    font-size: 0.80rem;
    border-radius: 4px;
}
```

---

### ?? Botones

| Clase Bootstrap | Módulo | Componente | Propósito |
|-----------------|--------|-----------|----------|
| `.btn` | `filters.css`, `results.css` | Botones generales | Clase base de botones |
| `.btn-primary` | `filters.css` | Botón Buscar | Botón principal de búsqueda |
| `.btn-sm` | `results.css` | Tabla de Resultados | Botones pequeños en acciones |
| `.btn-outline-primary` | `results.css` | Tabla de Resultados | Botones de contorno en acciones |

**Ubicación en código:**
```html
<!-- Home.razor - Botón Buscar -->
<button class="btn btn-primary app-boton-buscar">Buscar</button>

<!-- Tabla de Resultados - Botones de acción -->
<button class="btn btn-sm btn-outline-primary">Editar</button>
<button class="btn btn-sm btn-danger">Eliminar</button>
```

**Overrides en `results.css`:**
```css
.btn-sm {
    padding: 3px 6px;
    font-size: 0.75rem;
    border-radius: 4px;
}
```

---

### ?? Tablas

| Clase Bootstrap | Módulo | Componente | Propósito |
|-----------------|--------|-----------|----------|
| `.table` | `results.css` | Tabla de Resultados | Clase base de tabla |
| `.table-hover` | `results.css` | Tabla de Resultados | Efecto hover en filas |
| `.table-bordered` | `results.css` | Tabla de Resultados | Bordes alrededor de celdas |
| `.table-striped` | `results.css` | Tabla de Resultados | Filas alternadas (opcional) |

**Ubicación en código:**
```html
<!-- Home.razor - Tabla de Resultados -->
<table class="table table-hover table-bordered">
    <thead>
        <tr>
            <th>Fecha</th>
            <th>Descripción</th>
            <th>Acciones</th>
        </tr>
    </thead>
    <tbody>
        <tr>
            <td>2024-01-15</td>
            <td>Plano Edificio</td>
            <td>
                <button class="btn btn-sm">Descargar</button>
            </td>
        </tr>
    </tbody>
</table>
```

**Overrides en `results.css`:**
```css
.table {
    font-size: 0.80rem;
}

.table thead th {
    padding: 6px 6px;
    font-size: 0.78rem;
}

.table tbody td {
    padding: 6px 6px;
}

.table tbody tr:hover {
    background-color: rgba(13, 110, 253, 0.03);
}
```

---

### ??? Badges/Etiquetas

| Clase Bootstrap | Módulo | Componente | Propósito |
|-----------------|--------|-----------|----------|
| `.badge` | `results.css` | Tabla de Resultados | Etiqueta para estados |
| `.bg-primary` | `results.css` | Tabla de Resultados | Fondo azul para badge |
| `.bg-success` | `results.css` | Tabla de Resultados | Fondo verde para badge |
| `.bg-secondary` | `results.css` | Tabla de Resultados | Fondo gris para badge |

**Ubicación en código:**
```html
<!-- Home.razor - Estado en Tabla -->
<span class="badge bg-success">Aprobado</span>
<span class="badge bg-warning">Pendiente</span>
<span class="badge bg-danger">Rechazado</span>
```

**Overrides en `results.css`:**
```css
.badge {
    padding: 3px 6px;
    font-size: 0.70rem;
}
```

---

### ?? Utilidades de Flexbox

| Clase Bootstrap | Módulo | Componente | Propósito |
|-----------------|--------|-----------|----------|
| `.d-flex` | `topbar.css` | Barra Superior | Activa Flexbox |
| `.align-items-center` | `topbar.css` | Barra Superior | Alinea verticalmente |
| `.align-items-end` | `filters.css` | Panel de Filtros | Alinea al final (bottom) |
| `.justify-content-between` | `topbar.css` | Barra Superior | Distribuye elementos |

**Ubicación en código:**
```html
<!-- TopRow.razor - Barra Superior -->
<div class="app-barra-superior d-flex align-items-center">
    <button class="app-btn-agregar">+ Agregar</button>
    <div class="app-usuario-box">Usuario</div>
    <a class="app-btn-salir">Cerrar sesión</a>
</div>

<!-- Home.razor - Filtros alineados -->
<div class="row g-3 align-items-end">
    <div class="col-lg-3">
        <label class="form-label">Filtro</label>
        <input class="form-control"/>
    </div>
    <button class="btn btn-primary">Buscar</button>
</div>
```

---

### ?? Utilidades de Espaciado

| Clase Bootstrap | Módulo | Componente | Propósito |
|-----------------|--------|-----------|----------|
| `.w-100` | `sidebar.css` | Menú | Ancho 100% |
| `.mt-2` | General | Varios | Margen superior |
| `.mb-2` | General | Varios | Margen inferior |
| `.me-1` | General | Varios | Margen derecha |
| `.py-5` | General | Varios | Padding Y-axis |

---

### ?? Utilidades de Colores y Texto

| Clase Bootstrap | Módulo | Componente | Propósito |
|-----------------|--------|-----------|----------|
| `.text-center` | `results.css` | Tabla de Resultados | Alinea texto al centro |
| `.text-muted` | General | Varios | Texto deshabilitado/gris |
| `.text-decoration-none` | `sidebar.css` | Menú | Quita subrayado de links |

---

### ?? Tipografía/Iconos

| Clase Bootstrap | Módulo | Componente | Propósito |
|-----------------|--------|-----------|----------|
| `.bi` | General | Varios | Clase base Bootstrap Icons |
| `.bi-inbox` | General | Varios | Icono de bandeja (ejemplo) |
| `.fs-1` | General | Varios | Font size 1 (muy grande) |

---

## ?? Notas Técnicas para Desarrolladores

1. **Importante**: Este framework está diseñado para desarrollarse sobre la base de Bootstrap. Asegúrese de tener Bootstrap correctamente referenciado en su proyecto.

2. **Compatibilidad**: Verificado con las últimas versiones estables de Bootstrap y .NET Blazor.

3. **Íconos**: Para los íconos de Bootstrap, asegúrese de incluir la referencia a Bootstrap Icons si se utilizan en el proyecto.

4. **Documentación**: Consulte los comentarios en el código y esta documentación para comprender la estructura y el uso.

5. **Asesoría**: Para problemas avanzados, considere consultar a un experto en Bootstrap y Blazor.

6. **Licencia**: Este framework es de uso libre para ser utilizado con el sistema de Gestión de ID.

7. **Soporte**: Para soporte, contactar al equipo de desarrollo a través de los canales internos.

---

## ?? Ejemplos Prácticos

### Ejemplo 1: Crear un Panel Filtrable

```razor
<!-- Home.razor -->
<div class="app-gestor-documentos">
    <!-- Panel de filtros -->
    <div class="app-panel-filtros">
        <div class="app-encabezado-panel">
            <h5>Filtros de Búsqueda</h5>
        </div>
        <div class="app-cuerpo-panel">
            <div class="row g-3">
                <div class="col-lg-3 col-md-6">
                    <label class="form-label">Fecha</label>
                    <InputText @bind-Value="filtro1" class="form-control" type="date"/>
                </div>
                <div class="col-lg-3 col-md-6">
                    <label class="form-label">Descripción</label>
                    <InputText @bind-Value="filtro2" class="form-control"/>
                </div>
                <div class="col-lg-3 col-md-6 d-flex align-items-end">
                    <button class="btn btn-primary app-boton-buscar w-100">Buscar</button>
                </div>
            </div>
        </div>
    </div>

    <!-- Sección de resultados -->
    <div class="app-seccion-resultados">
        <div class="app-encabezado-resultados">
            <h5>Resultados</h5>
        </div>
        <div class="app-contenedor-tabla">
            <table class="table table-hover table-bordered">
                <thead>
                    <tr>
                        <th>Fecha</th>
                        <th>Descripción</th>
                        <th>Estado</th>
                        <th>Acciones</th>
                    </tr>
                </thead>
                <tbody>
                    <tr>
                        <td>2024-01-15</td>
                        <td>Plano Edificio</td>
                        <td><span class="badge bg-success">Aprobado</span></td>
                        <td>
                            <button class="btn btn-sm btn-outline-primary">Editar</button>
                            <button class="btn btn-sm btn-danger">Eliminar</button>
                        </td>
                    </tr>
                </tbody>
            </table>
        </div>
    </div>
</div>
```

### Ejemplo 2: Usar la Barra Superior

```razor
<!-- TopRow.razor -->
<div class="app-barra-superior">
    <button class="app-btn-agregar" @onclick="Agregar">
        + Agregar plano
    </button>
    
    <div class="app-usuario-box">
        Usuario Actual
    </div>
    
    <a class="app-btn-salir" href="">
        Cerrar sesión
    </a>
</div>
```

### Ejemplo 3: Responsive en Diferentes Tamaños

```html
<!-- Automáticamente se adapta según el breakpoint -->

<!-- MÓVIL (< 641px): Estructura vertical -->
<!-- Menú hamburguesa activo
     Barra lateral oculta
     Contenido a pantalla completa
     Filtros en 1 columna -->

<!-- TABLET (641px - 1099px): Transición -->
<!-- Menú hamburguesa desactivo
     Barra lateral visible pero compacta
     Filtros en 2 columnas (col-md-6) -->

<!-- DESKTOP (? 1100px): Interfaz completa -->
<!-- Barra lateral fija a la izquierda (180px)
     Contenido flexible a la derecha
     Filtros en una sola fila (col-lg-3) -->
```

---

## ?? Troubleshooting Común

### Problema: Las clases no se aplican

**Solución**: Verifica que:
1. El framework.css está importado en App.razor
2. Usas nombres de clases con prefijo `.app-`
3. Los nombres están en kebab-case (guiones, no espacios)

### Problema: Los estilos se superponen con Bootstrap

**Solución**: El framework está diseñado para complementar Bootstrap, no reemplazarlo. Si hay conflictos:
1. Verifica que framework.css se importa DESPUÉS de bootstrap.min.css
2. Usa clases específicas del framework (.app-*) en lugar de clases genéricas

### Problema: Responsive no funciona en móvil

**Solución**: Verifica en App.razor que tienes el viewport meta tag:
```html
<meta name="viewport" content="width=device-width, initial-scale=1.0" />
```

### Problema: Grid/Columnas no se distribuyen correctamente

**Solución**: Asegúrate de:
1. Usar `.row` como contenedor de columnas
2. Usar `.col-lg-X` para desktop y `.col-md-X` para tablet
3. El total de columnas sea 12 o usar `flex: 1 1 auto` en módulos personalizados

---

## ?? Notas Técnicas para Desarrolladores

1. **Importante**: Este framework está diseñado para desarrollarse sobre la base de Bootstrap. Asegúrese de tener Bootstrap correctamente referenciado en su proyecto.

2. **Compatibilidad**: Verificado con las últimas versiones estables de Bootstrap y .NET Blazor.

3. **Íconos**: Para los íconos de Bootstrap, asegúrese de incluir la referencia a Bootstrap Icons si se utilizan en el proyecto.

4. **Documentación**: Consulte los comentarios en el código y esta documentación para comprender la estructura y el uso.

5. **Asesoría**: Para problemas avanzados, considere consultar a un experto en Bootstrap y Blazor.

6. **Licencia**: Este framework es de uso libre para ser utilizado con el sistema de Gestión de ID.

7. **Soporte**: Para soporte, contactar al equipo de desarrollo a través de los canales internos.

---

## ?? Ejemplos Prácticos

### Ejemplo 1: Crear un Panel Filtrable

```razor
<!-- Home.razor -->
<div class="app-gestor-documentos">
    <!-- Panel de filtros -->
    <div class="app-panel-filtros">
        <div class="app-encabezado-panel">
            <h5>Filtros de Búsqueda</h5>
        </div>
        <div class="app-cuerpo-panel">
            <div class="row g-3">
                <div class="col-lg-3 col-md-6">
                    <label class="form-label">Fecha</label>
                    <InputText @bind-Value="filtro1" class="form-control" type="date"/>
                </div>
                <div class="col-lg-3 col-md-6">
                    <label class="form-label">Descripción</label>
                    <InputText @bind-Value="filtro2" class="form-control"/>
                </div>
                <div class="col-lg-3 col-md-6 d-flex align-items-end">
                    <button class="btn btn-primary app-boton-buscar w-100">Buscar</button>
                </div>
            </div>
        </div>
    </div>

    <!-- Sección de resultados -->
    <div class="app-seccion-resultados">
        <div class="app-encabezado-resultados">
            <h5>Resultados</h5>
        </div>
        <div class="app-contenedor-tabla">
            <table class="table table-hover table-bordered">
                <thead>
                    <tr>
                        <th>Fecha</th>
                        <th>Descripción</th>
                        <th>Estado</th>
                        <th>Acciones</th>
                    </tr>
                </thead>
                <tbody>
                    <tr>
                        <td>2024-01-15</td>
                        <td>Plano Edificio</td>
                        <td><span class="badge bg-success">Aprobado</span></td>
                        <td>
                            <button class="btn btn-sm btn-outline-primary">Editar</button>
                            <button class="btn btn-sm btn-danger">Eliminar</button>
                        </td>
                    </tr>
                </tbody>
            </table>
        </div>
    </div>
</div>
```

### Ejemplo 2: Usar la Barra Superior

```razor
<!-- TopRow.razor -->
<div class="app-barra-superior">
    <button class="app-btn-agregar" @onclick="Agregar">
        + Agregar plano
    </button>
    
    <div class="app-usuario-box">
        Usuario Actual
    </div>
    
    <a class="app-btn-salir" href="">
        Cerrar sesión
    </a>
</div>
```

### Ejemplo 3: Responsive en Diferentes Tamaños

```html
<!-- Automáticamente se adapta según el breakpoint -->

<!-- MÓVIL (< 641px): Estructura vertical -->
<!-- Menú hamburguesa activo
     Barra lateral oculta
     Contenido a pantalla completa
     Filtros en 1 columna -->

<!-- TABLET (641px - 1099px): Transición -->
<!-- Menú hamburguesa desactivo
     Barra lateral visible pero compacta
     Filtros en 2 columnas (col-md-6) -->

<!-- DESKTOP (? 1100px): Interfaz completa -->
<!-- Barra lateral fija a la izquierda (180px)
     Contenido flexible a la derecha
     Filtros en una sola fila (col-lg-3) -->
```

---

## ?? Troubleshooting Común

### Problema: Las clases no se aplican

**Solución**: Verifica que:
1. El framework.css está importado en App.razor
2. Usas nombres de clases con prefijo `.app-`
3. Los nombres están en kebab-case (guiones, no espacios)

### Problema: Los estilos se superponen con Bootstrap

**Solución**: El framework está diseñado para complementar Bootstrap, no reemplazarlo. Si hay conflictos:
1. Verifica que framework.css se importa DESPUÉS de bootstrap.min.css
2. Usa clases específicas del framework (.app-*) en lugar de clases genéricas

### Problema: Responsive no funciona en móvil

**Solución**: Verifica en App.razor que tienes el viewport meta tag:
```html
<meta name="viewport" content="width=device-width, initial-scale=1.0" />
```

### Problema: Grid/Columnas no se distribuyen correctamente

**Solución**: Asegúrate de:
1. Usar `.row` como contenedor de columnas
2. Usar `.col-lg-X` para desktop y `.col-md-X` para tablet
3. El total de columnas sea 12 o usar `flex: 1 1 auto` en módulos personalizados

---

## ?? Notas Técnicas para Desarrolladores

1. **Importante**: Este framework está diseñado para desarrollarse sobre la base de Bootstrap. Asegúrese de tener Bootstrap correctamente referenciado en su proyecto.

2. **Compatibilidad**: Verificado con las últimas versiones estables de Bootstrap y .NET Blazor.

3. **Íconos**: Para los íconos de Bootstrap, asegúrese de incluir la referencia a Bootstrap Icons si se utilizan en el proyecto.

4. **Documentación**: Consulte los comentarios en el código y esta documentación para comprender la estructura y el uso.

5. **Asesoría**: Para problemas avanzados, considere consultar a un experto en Bootstrap y Blazor.

6. **Licencia**: Este framework es de uso libre para ser utilizado con el sistema de Gestión de ID.

7. **Soporte**: Para soporte, contactar al equipo de desarrollo a través de los canales internos.

---

## ?? Ejemplos Prácticos

### Ejemplo 1: Crear un Panel Filtrable

```razor
<!-- Home.razor -->
<div class="app-gestor-documentos">
    <!-- Panel de filtros -->
    <div class="app-panel-filtros">
        <div class="app-encabezado-panel">
            <h5>Filtros de Búsqueda</h5>
        </div>
        <div class="app-cuerpo-panel">
            <div class="row g-3">
                <div class="col-lg-3 col-md-6">
                    <label class="form-label">Fecha</label>
                    <InputText @bind-Value="filtro1" class="form-control" type="date"/>
                </div>
                <div class="col-lg-3 col-md-6">
                    <label class="form-label">Descripción</label>
                    <InputText @bind-Value="filtro2" class="form-control"/>
                </div>
                <div class="col-lg-3 col-md-6 d-flex align-items-end">
                    <button class="btn btn-primary app-boton-buscar w-100">Buscar</button>
                </div>
            </div>
        </div>
    </div>

    <!-- Sección de resultados -->
    <div class="app-seccion-resultados">
        <div class="app-encabezado-resultados">
            <h5>Resultados</h5>
        </div>
        <div class="app-contenedor-tabla">
            <table class="table table-hover table-bordered">
                <thead>
                    <tr>
                        <th>Fecha</th>
                        <th>Descripción</th>
                        <th>Estado</th>
                        <th>Acciones</th>
                    </tr>
                </thead>
                <tbody>
                    <tr>
                        <td>2024-01-15</td>
                        <td>Plano Edificio</td>
                        <td><span class="badge bg-success">Aprobado</span></td>
                        <td>
                            <button class="btn btn-sm btn-outline-primary">Editar</button>
                            <button class="btn btn-sm btn-danger">Eliminar</button>
                        </td>
                    </tr>
                </tbody>
            </table>
        </div>
    </div>
</div>
```

### Ejemplo 2: Usar la Barra Superior

```razor
<!-- TopRow.razor -->
<div class="app-barra-superior">
    <button class="app-btn-agregar" @onclick="Agregar">
        + Agregar plano
    </button>
    
    <div class="app-usuario-box">
        Usuario Actual
    </div>
    
    <a class="app-btn-salir" href="">
        Cerrar sesión
    </a>
</div>
```

### Ejemplo 3: Responsive en Diferentes Tamaños

```html
<!-- Automáticamente se adapta según el breakpoint -->

<!-- MÓVIL (< 641px): Estructura vertical -->
<!-- Menú hamburguesa activo
     Barra lateral oculta
     Contenido a pantalla completa
     Filtros en 1 columna -->

<!-- TABLET (641px - 1099px): Transición -->
<!-- Menú hamburguesa desactivo
     Barra lateral visible pero compacta
     Filtros en 2 columnas (col-md-6) -->

<!-- DESKTOP (? 1100px): Interfaz completa -->
<!-- Barra lateral fija a la izquierda (180px)
     Contenido flexible a la derecha
     Filtros en una sola fila (col-lg-3) -->
```

---

## ?? Troubleshooting Común

### Problema: Las clases no se aplican

**Solución**: Verifica que:
1. El framework.css está importado en App.razor
2. Usas nombres de clases con prefijo `.app-`
3. Los nombres están en kebab-case (guiones, no espacios)

### Problema: Los estilos se superponen con Bootstrap

**Solución**: El framework está diseñado para complementar Bootstrap, no reemplazarlo. Si hay conflictos:
1. Verifica que framework.css se importa DESPUÉS de bootstrap.min.css
2. Usa clases específicas del framework (.app-*) en lugar de clases genéricas

### Problema: Responsive no funciona en móvil

**Solución**: Verifica en App.razor que tienes el viewport meta tag:
```html
<meta name="viewport" content="width=device-width, initial-scale=1.0" />
```

### Problema: Grid/Columnas no se distribuyen correctamente

**Solución**: Asegúrate de:
1. Usar `.row` como contenedor de columnas
2. Usar `.col-lg-X` para desktop y `.col-md-X` para tablet
3. El total de columnas sea 12 o usar `flex: 1 1 auto` en módulos personalizados

---

## ?? Notas Técnicas para Desarrolladores

1. **Importante**: Este framework está diseñado para desarrollarse sobre la base de Bootstrap. Asegúrese de tener Bootstrap correctamente referenciado en su proyecto.

2. **Compatibilidad**: Verificado con las últimas versiones estables de Bootstrap y .NET Blazor.

3. **Íconos**: Para los íconos de Bootstrap, asegúrese de incluir la referencia a Bootstrap Icons si se utilizan en el proyecto.

4. **Documentación**: Consulte los comentarios en el código y esta documentación para comprender la estructura y el uso.

5. **Asesoría**: Para problemas avanzados, considere consultar a un experto en Bootstrap y Blazor.

6. **Licencia**: Este framework es de uso libre para ser utilizado con el sistema de Gestión de ID.

7. **Soporte**: Para soporte, contactar al equipo de desarrollo a través de los canales internos.

---

## ?? Ejemplos Prácticos

### Ejemplo 1: Crear un Panel Filtrable

```razor
<!-- Home.razor -->
<div class="app-gestor-documentos">
    <!-- Panel de filtros -->
    <div class="app-panel-filtros">
        <div class="app-encabezado-panel">
            <h5>Filtros de Búsqueda</h5>
        </div>
        <div class="app-cuerpo-panel">
            <div class="row g-3">
                <div class="col-lg-3 col-md-6">
                    <label class="form-label">Fecha</label>
                    <InputText @bind-Value="filtro1" class="form-control" type="date"/>
                </div>
                <div class="col-lg-3 col-md-6">
                    <label class="form-label">Descripción</label>
                    <InputText @bind-Value="filtro2" class="form-control"/>
                </div>
                <div class="col-lg-3 col-md-6 d-flex align-items-end">
                    <button class="btn btn-primary app-boton-buscar w-100">Buscar</button>
                </div>
            </div>
        </div>
    </div>

    <!-- Sección de resultados -->
    <div class="app-seccion-resultados">
        <div class="app-encabezado-resultados">
            <h5>Resultados</h5>
        </div>
        <div class="app-contenedor-tabla">
            <table class="table table-hover table-bordered">
                <thead>
                    <tr>
                        <th>Fecha</th>
                        <th>Descripción</th>
                        <th>Estado</th>
                        <th>Acciones</th>
                    </tr>
                </thead>
                <tbody>
                    <tr>
                        <td>2024-01-15</td>
                        <td>Plano Edificio</td>
                        <td><span class="badge bg-success">Aprobado</span></td>
                        <td>
                            <button class="btn btn-sm btn-outline-primary">Editar</button>
                            <button class="btn btn-sm btn-danger">Eliminar</button>
                        </td>
                    </tr>
                </tbody>
            </table>
        </div>
    </div>
</div>
```

### Ejemplo 2: Usar la Barra Superior

```razor
<!-- TopRow.razor -->
<div class="app-barra-superior">
    <button class="app-btn-agregar" @onclick="Agregar">
        + Agregar plano
    </button>
    
    <div class="app-usuario-box">
        Usuario Actual
    </div>
    
    <a class="app-btn-salir" href="">
        Cerrar sesión
    </a>
</div>
```

### Ejemplo 3: Responsive en Diferentes Tamaños

```html
<!-- Automáticamente se adapta según el breakpoint -->

<!-- MÓVIL (< 641px): Estructura vertical -->
<!-- Menú hamburguesa activo
     Barra lateral oculta
     Contenido a pantalla completa
     Filtros en 1 columna -->

<!-- TABLET (641px - 1099px): Transición -->
<!-- Menú hamburguesa desactivo
     Barra lateral visible pero compacta
     Filtros en 2 columnas (col-md-6) -->

<!-- DESKTOP (? 1100px): Interfaz completa -->
<!-- Barra lateral fija a la izquierda (180px)
     Contenido flexible a la derecha
     Filtros en una sola fila (col-lg-3) -->
```

---

## ?? Troubleshooting Común

### Problema: Las clases no se aplican

**Solución**: Verifica que:
1. El framework.css está importado en App.razor
2. Usas nombres de clases con prefijo `.app-`
3. Los nombres están en kebab-case (guiones, no espacios)

### Problema: Los estilos se superponen con Bootstrap

**Solución**: El framework está diseñado para complementar Bootstrap, no reemplazarlo. Si hay conflictos:
1. Verifica que framework.css se importa DESPUÉS de bootstrap.min.css
2. Usa clases específicas del framework (.app-*) en lugar de clases genéricas

### Problema: Responsive no funciona en móvil

**Solución**: Verifica en App.razor que tienes el viewport meta tag:
```html
<meta name="viewport" content="width=device-width, initial-scale=1.0" />
```

### Problema: Grid/Columnas no se distribuyen correctamente

**Solución**: Asegúrate de:
1. Usar `.row` como contenedor de columnas
2. Usar `.col-lg-X` para desktop y `.col-md-X` para tablet
3. El total de columnas sea 12 o usar `flex: 1 1 auto` en módulos personalizados

---

## ?? Notas Técnicas para Desarrolladores

1. **Importante**: Este framework está diseñado para desarrollarse sobre la base de Bootstrap. Asegúrese de tener Bootstrap correctamente referenciado en su proyecto.

2. **Compatibilidad**: Verificado con las últimas versiones estables de Bootstrap y .NET Blazor.

3. **Íconos**: Para los íconos de Bootstrap, asegúrese de incluir la referencia a Bootstrap Icons si se utilizan en el proyecto.

4. **Documentación**: Consulte los comentarios en el código y esta documentación para comprender la estructura y el uso.

5. **Asesoría**: Para problemas avanzados, considere consultar a un experto en Bootstrap y Blazor.

6. **Licencia**: Este framework es de uso libre para ser utilizado con el sistema de Gestión de ID.

7. **Soporte**: Para soporte, contactar al equipo de desarrollo a través de los canales internos.

---

## ?? Ejemplos Prácticos

### Ejemplo 1: Crear un Panel Filtrable

```razor
<!-- Home.razor -->
<div class="app-gestor-documentos">
    <!-- Panel de filtros -->
    <div class="app-panel-filtros">
        <div class="app-encabezado-panel">
            <h5>Filtros de Búsqueda</h5>
        </div>
        <div class="app-cuerpo-panel">
            <div class="row g-3">
                <div class="col-lg-3 col-md-6">
                    <label class="form-label">Fecha</label>
                    <InputText @bind-Value="filtro1" class="form-control" type="date"/>
                </div>
                <div class="col-lg-3 col-md-6">
                    <label class="form-label">Descripción</label>
                    <InputText @bind-Value="filtro2" class="form-control"/>
                </div>
                <div class="col-lg-3 col-md-6 d-flex align-items-end">
                    <button class="btn btn-primary app-boton-buscar w-100">Buscar</button>
                </div>
            </div>
        </div>
    </div>

    <!-- Sección de resultados -->
    <div class="app-seccion-resultados">
        <div class="app-encabezado-resultados">
            <h5>Resultados</h5>
        </div>
        <div class="app-contenedor-tabla">
            <table class="table table-hover table-bordered">
                <thead>
                    <tr>
                        <th>Fecha</th>
                        <th>Descripción</th>
                        <th>Estado</th>
                        <th>Acciones</th>
                    </tr>
                </thead>
                <tbody>
                    <tr>
                        <td>2024-01-15</td>
                        <td>Plano Edificio</td>
                        <td><span class="badge bg-success">Aprobado</span></td>
                        <td>
                            <button class="btn btn-sm btn-outline-primary">Editar</button>
                            <button class="btn btn-sm btn-danger">Eliminar</button>
                        </td>
                    </tr>
                </tbody>
            </table>
        </div>
    </div>
</div>
```

### Ejemplo 2: Usar la Barra Superior

```razor
<!-- TopRow.razor -->
<div class="app-barra-superior">
    <button class="app-btn-agregar" @onclick="Agregar">
        + Agregar plano
    </button>
    
    <div class="app-usuario-box">
        Usuario Actual
    </div>
    
    <a class="app-btn-salir" href="">
        Cerrar sesión
    </a>
</div>
```

### Ejemplo 3: Responsive en Diferentes Tamaños

```html
<!-- Automáticamente se adapta según el breakpoint -->

<!-- MÓVIL (< 641px): Estructura vertical -->
<!-- Menú hamburguesa activo
     Barra lateral oculta
     Contenido a pantalla completa
     Filtros en 1 columna -->

<!-- TABLET (641px - 1099px): Transición -->
<!-- Menú hamburguesa desactivo
     Barra lateral visible pero compacta
     Filtros en 2 columnas (col-md-6) -->

<!-- DESKTOP (? 1100px): Interfaz completa -->
<!-- Barra lateral fija a la izquierda (180px)
     Contenido flexible a la derecha
     Filtros en una sola fila (col-lg-3) -->
```

---

## ?? Troubleshooting Común

### Problema: Las clases no se aplican

**Solución**: Verifica que:
1. El framework.css está importado en App.razor
2. Usas nombres de clases con prefijo `.app-`
3. Los nombres están en kebab-case (guiones, no espacios)

### Problema: Los estilos se superponen con Bootstrap

**Solución**: El framework está diseñado para complementar Bootstrap, no reemplazarlo. Si hay conflictos:
1. Verifica que framework.css se importa DESPUÉS de bootstrap.min.css
2. Usa clases específicas del framework (.app-*) en lugar de clases genéricas

### Problema: Responsive no funciona en móvil

**Solución**: Verifica en App.razor que tienes el viewport meta tag:
```html
<meta name="viewport" content="width=device-width, initial-scale=1.0" />
```

### Problema: Grid/Columnas no se distribuyen correctamente

**Solución**: Asegúrate de:
1. Usar `.row` como contenedor de columnas
2. Usar `.col-lg-X` para desktop y `.col-md-X` para tablet
3. El total de columnas sea 12 o usar `flex: 1 1 auto` en módulos personalizados

---

## ?? Notas Técnicas para Desarrolladores

1. **Importante**: Este framework está diseñado para desarrollarse sobre la base de Bootstrap. Asegúrese de tener Bootstrap correctamente referenciado en su proyecto.

2. **Compatibilidad**: Verificado con las últimas versiones estables de Bootstrap y .NET Blazor.

3. **Íconos**: Para los íconos de Bootstrap, asegúrese de incluir la referencia a Bootstrap Icons si se utilizan en el proyecto.

4. **Documentación**: Consulte los comentarios en el código y esta documentación para comprender la estructura y el uso.

5. **Asesoría**: Para problemas avanzados, considere consultar a un experto en Bootstrap y Blazor.

6. **Licencia**: Este framework es de uso libre para ser utilizado con el sistema de Gestión de ID.

7. **Soporte**: Para soporte, contactar al equipo de desarrollo a través de los canales internos.

---

## ?? Ejemplos Prácticos

### Ejemplo 1: Crear un Panel Filtrable

```razor
<!-- Home.razor -->
<div class="app-gestor-documentos">
    <!-- Panel de filtros -->
    <div class="app-panel-filtros">
        <div class="app-encabezado-panel">
            <h5>Filtros de Búsqueda</h5>
        </div>
        <div class="app-cuerpo-panel">
            <div class="row g-3">
                <div class="col-lg-3 col-md-6">
                    <label class="form-label">Fecha</label>
                    <InputText @bind-Value="filtro1" class="form-control" type="date"/>
                </div>
                <div class="col-lg-3 col-md-6">
                    <label class="form-label">Descripción</label>
                    <InputText @bind-Value="filtro2" class="form-control"/>
                </div>
                <div class="col-lg-3 col-md-6 d-flex align-items-end">
                    <button class="btn btn-primary app-boton-buscar w-100">Buscar</button>
                </div>
            </div>
        </div>
    </div>

    <!-- Sección de resultados -->
    <div class="app-seccion-resultados">
        <div class="app-encabezado-resultados">
            <h5>Resultados</h5>
        </div>
        <div class="app-contenedor-tabla">
            <table class="table table-hover table-bordered">
                <thead>
                    <tr>
                        <th>Fecha</th>
                        <th>Descripción</th>
                        <th>Estado</th>
                        <th>Acciones</th>
                    </tr>
                </thead>
                <tbody>
                    <tr>
                        <td>2024-01-15</td>
                        <td>Plano Edificio</td>
                        <td><span class="badge bg-success">Aprobado</span></td>
                        <td>
                            <button class="btn btn-sm btn-outline-primary">Editar</button>
                            <button class="btn btn-sm btn-danger">Eliminar</button>
                        </td>
                    </tr>
                </tbody>
            </table>
        </div>
    </div>
</div>
```

### Ejemplo 2: Usar la Barra Superior

```razor
<!-- TopRow.razor -->
<div class="app-barra-superior">
    <button class="app-btn-agregar" @onclick="Agregar">
        + Agregar plano
    </button>
    
    <div class="app-usuario-box">
        Usuario Actual
    </div>
    
    <a class="app-btn-salir" href="">
        Cerrar sesión
    </a>
</div>
```

### Ejemplo 3: Responsive en Diferentes Tamaños

```html
<!-- Automáticamente se adapta según el breakpoint -->

<!-- MÓVIL (< 641px): Estructura vertical -->
<!-- Menú hamburguesa activo
     Barra lateral oculta
     Contenido a pantalla completa
     Filtros en 1 columna -->

<!-- TABLET (641px - 1099px): Transición -->
<!-- Menú hamburguesa desactivo
     Barra lateral visible pero compacta
     Filtros en 2 columnas (col-md-6) -->

<!-- DESKTOP (? 1100px): Interfaz completa -->
<!-- Barra lateral fija a la izquierda (180px)
     Contenido flexible a la derecha
     Filtros en una sola fila (col-lg-3) -->
```

---

## ?? Troubleshooting Común

### Problema: Las clases no se aplican

**Solución**: Verifica que:
1. El framework.css está importado en App.razor
2. Usas nombres de clases con prefijo `.app-`
3. Los nombres están en kebab-case (guiones, no espacios)

### Problema: Los estilos se superponen con Bootstrap

**Solución**: El framework está diseñado para complementar Bootstrap, no reemplazarlo. Si hay conflictos:
1. Verifica que framework.css se importa DESPUÉS de bootstrap.min.css
2. Usa clases específicas del framework (.app-*) en lugar de clases genéricas

### Problema: Responsive no funciona en móvil

**Solución**: Verifica en App.razor que tienes el viewport meta tag:
```html
<meta name="viewport" content="width=device-width, initial-scale=1.0" />
```

### Problema: Grid/Columnas no se distribuyen correctamente

**Solución**: Asegúrate de:
1. Usar `.row` como contenedor de columnas
2. Usar `.col-lg-X` para desktop y `.col-md-X` para tablet
3. El total de columnas sea 12 o usar `flex: 1 1 auto` en módulos personalizados

---

## ?? Notas Técnicas para Desarrolladores

1. **Importante**: Este framework está diseñado para desarrollarse sobre la base de Bootstrap. Asegúrese de tener Bootstrap correctamente referenciado en su proyecto.

2. **Compatibilidad**: Verificado con las últimas versiones estables de Bootstrap y .NET Blazor.

3. **Íconos**: Para los íconos de Bootstrap, asegúrese de incluir la referencia a Bootstrap Icons si se utilizan en el proyecto.

4. **Documentación**: Consulte los comentarios en el código y esta documentación para comprender la estructura y el uso.

5. **Asesoría**: Para problemas avanzados, considere consultar a un experto en Bootstrap y Blazor.

6. **Licencia**: Este framework es de uso libre para ser utilizado con el sistema de Gestión de ID.

7. **Soporte**: Para soporte, contactar al equipo de desarrollo a través de los canales internos.

---

## ?? Ejemplos Prácticos

### Ejemplo 1: Crear un Panel Filtrable

```razor
<!-- Home.razor -->
<div class="app-gestor-documentos">
    <!-- Panel de filtros -->
    <div class="app-panel-filtros">
        <div class="app-encabezado-panel">
            <h5>Filtros de Búsqueda</h5>
        </div>
        <div class="app-cuerpo-panel">
            <div class="row g-3">
                <div class="col-lg-3 col-md-6">
                    <label class="form-label">Fecha</label>
                    <InputText @bind-Value="filtro1" class="form-control" type="date"/>
                </div>
                <div class="col-lg-3 col-md-6">
                    <label class="form-label">Descripción</label>
                    <InputText @bind-Value="filtro2" class="form-control"/>
                </div>
                <div class="col-lg-3 col-md-6 d-flex align-items-end">
                    <button class="btn btn-primary app-boton-buscar w-100">Buscar</button>
                </div>
            </div>
        </div>
    </div>

    <!-- Sección de resultados -->
    <div class="app-seccion-resultados">
        <div class="app-encabezado-resultados">
            <h5>Resultados</h5>
        </div>
        <div class="app-contenedor-tabla">
            <table class="table table-hover table-bordered">
                <thead>
                    <tr>
                        <th>Fecha</th>
                        <th>Descripción</th>
                        <th>Estado</th>
                        <th>Acciones</th>
                    </tr>
                </thead>
                <tbody>
                    <tr>
                        <td>2024-01-15</td>
                        <td>Plano Edificio</td>
                        <td><span class="badge bg-success">Aprobado</span></td>
                        <td>
                            <button class="btn btn-sm btn-outline-primary">Editar</button>
                            <button class="btn btn-sm btn-danger">Eliminar</button>
                        </td>
                    </tr>
                </tbody>
            </table>
        </div>
    </div>
</div>
```

### Ejemplo 2: Usar la Barra Superior

```razor
<!-- TopRow.razor -->
<div class="app-barra-superior">
    <button class="app-btn-agregar" @onclick="Agregar">
        + Agregar plano
    </button>
    
    <div class="app-usuario-box">
        Usuario Actual
    </div>
    
    <a class="app-btn-salir" href="">
        Cerrar sesión
    </a>
</div>
```

### Ejemplo 3: Responsive en Diferentes Tamaños

```html
<!-- Automáticamente se adapta según el breakpoint -->

<!-- MÓVIL (< 641px): Estructura vertical -->
<!-- Menú hamburguesa activo
     Barra lateral oculta
     Contenido a pantalla completa
     Filtros en 1 columna -->

<!-- TABLET (641px - 1099px): Transición -->
<!-- Menú hamburguesa desactivo
     Barra lateral visible pero compacta
     Filtros en 2 columnas (col-md-6) -->

<!-- DESKTOP (? 1100px): Interfaz completa -->
<!-- Barra lateral fija a la izquierda (180px)
     Contenido flexible a la derecha
     Filtros en una sola fila (col-lg-3) -->
```

---

## ?? Troubleshooting Común

### Problema: Las clases no se aplican

**Solución**: Verifica que:
1. El framework.css está importado en App.razor
2. Usas nombres de clases con prefijo `.app-`
3. Los nombres están en kebab-case (guiones, no espacios)

### Problema: Los estilos se superponen con Bootstrap

**Solución**: El framework está diseñado para complementar Bootstrap, no reemplazarlo. Si hay conflictos:
1. Verifica que framework.css se importa DESPUÉS de bootstrap.min.css
2. Usa clases específicas del framework (.app-*) en lugar de clases genéricas

### Problema: Responsive no funciona en móvil

**Solución**: Verifica en App.razor que tienes el viewport meta tag:
```html
<meta name="viewport" content="width=device-width, initial-scale=1.0" />
```

### Problema: Grid/Columnas no se distribuyen correctamente

**Solución**: Asegúrate de:
1. Usar `.row` como contenedor de columnas
2. Usar `.col-lg-X` para desktop y `.col-md-X` para tablet
3. El total de columnas sea 12 o usar `flex: 1 1 auto` en módulos personalizados

---

## ?? Notas Técnicas para Desarrolladores

1. **Importante**: Este framework está diseñado para desarrollarse sobre la base de Bootstrap. Asegúrese de tener Bootstrap correctamente referenciado en su proyecto.

2. **Compatibilidad**: Verificado con las últimas versiones estables de Bootstrap y .NET Blazor.

3. **Íconos**: Para los íconos de Bootstrap, asegúrese de incluir la referencia a Bootstrap Icons si se utilizan en el proyecto.

4. **Documentación**: Consulte los comentarios en el código y esta documentación para comprender la estructura y el uso.

5. **Asesoría**: Para problemas avanzados, considere consultar a un experto en Bootstrap y Blazor.

6. **Licencia**: Este framework es de uso libre para ser utilizado con el sistema de Gestión de ID.

7. **Soporte**: Para soporte, contactar al equipo de desarrollo a través de los canales internos.

---

## ?? Ejemplos Prácticos

### Ejemplo 1: Crear un Panel Filtrable

```razor
<!-- Home.razor -->
<div class="app-gestor-documentos">
    <!-- Panel de filtros -->
    <div class="app-panel-filtros">
        <div class="app-encabezado-panel">
            <h5>Filtros de Búsqueda</h5>
        </div>
        <div class="app-cuerpo-panel">
            <div class="row g-3">
                <div class="col-lg-3 col-md-6">
                    <label class="form-label">Fecha</label>
                    <InputText @bind-Value="filtro1" class="form-control" type="date"/>
                </div>
                <div class="col-lg-3 col-md-6">
                    <label class="form-label">Descripción</label>
                    <InputText @bind-Value="filtro2" class="form-control"/>
                </div>
                <div class="col-lg-3 col-md-6 d-flex align-items-end">
                    <button class="btn btn-primary app-boton-buscar w-100">Buscar</button>
                </div>
            </div>
        </div>
    </div>

    <!-- Sección de resultados -->
    <div class="app-seccion-resultados">
        <div class="app-encabezado-resultados">
            <h5>Resultados</h5>
        </div>
        <div class="app-contenedor-tabla">
            <table class="table table-hover table-bordered">
                <thead>
                    <tr>
                        <th>Fecha</th>
                        <th>Descripción</th>
                        <th>Estado</th>
                        <th>Acciones</th>
                    </tr>
                </thead>
                <tbody>
                    <tr>
                        <td>2024-01-15</td>
                        <td>Plano Edificio</td>
                        <td><span class="badge bg-success">Aprobado</span></td>
                        <td>
                            <button class="btn btn-sm btn-outline-primary">Editar</button>
                            <button class="btn btn-sm btn-danger">Eliminar</button>
                        </td>
                    </tr>
                </tbody>
            </table>
        </div>
    </div>
</div>
```

### Ejemplo 2: Usar la Barra Superior

```razor
<!-- TopRow.razor -->
<div class="app-barra-superior">
    <button class="app-btn-agregar" @onclick="Agregar">
        + Agregar plano
    </button>
    
    <div class="app-usuario-box">
        Usuario Actual
    </div>
    
    <a class="app-btn-salir" href="">
        Cerrar sesión
    </a>
</div>
```

### Ejemplo 3: Responsive en Diferentes Tamaños

```html
<!-- Automáticamente se adapta según el breakpoint -->

<!-- MÓVIL (< 641px): Estructura vertical -->
<!-- Menú hamburguesa activo
     Barra lateral oculta
     Contenido a pantalla completa
     Filtros en 1 columna -->

<!-- TABLET (641px - 1099px): Transición -->
<!-- Menú hamburguesa desactivo
     Barra lateral visible pero compacta
     Filtros en 2 columnas (col-md-6) -->

<!-- DESKTOP (? 1100px): Interfaz completa -->
<!-- Barra lateral fija a la izquierda (180px)
     Contenido flexible a la derecha
     Filtros en una sola fila (col-lg-3) -->
```

---

## ?? Troubleshooting Común

### Problema: Las clases no se aplican

**Solución**: Verifica que:
1. El framework.css está importado en App.razor
2. Usas nombres de clases con prefijo `.app-`
3. Los nombres están en kebab-case (guiones, no espacios)

### Problema: Los estilos se superponen con Bootstrap

**Solución**: El framework está diseñado para complementar Bootstrap, no reemplazarlo. Si hay conflictos:
1. Verifica que framework.css se importa DESPUÉS de bootstrap.min.css
2. Usa clases específicas del framework (.app-*) en lugar de clases genéricas

### Problema: Responsive no funciona en móvil

**Solución**: Verifica en App.razor que tienes el viewport meta tag:
```html
<meta name="viewport" content="width=device-width, initial-scale=1.0" />
```

### Problema: Grid/Columnas no se distribuyen correctamente

**Solución**: Asegúrate de:
1. Usar `.row` como contenedor de columnas
2. Usar `.col-lg-X` para desktop y `.col-md-X` para tablet
3. El total de columnas sea 12 o usar `flex: 1 1 auto` en módulos personalizados

---

## ?? Notas Técnicas para Desarrolladores

1. **Importante**: Este framework está diseñado para desarrollarse sobre la base de Bootstrap. Asegúrese de tener Bootstrap correctamente referenciado en su proyecto.

2. **Compatibilidad**: Verificado con las últimas versiones estables de Bootstrap y .NET Blazor.

3. **Íconos**: Para los íconos de Bootstrap, asegúrese de incluir la referencia a Bootstrap Icons si se utilizan en el proyecto.

4. **Documentación**: Consulte los comentarios en el código y esta documentación para comprender la estructura y el uso.

5. **Asesoría**: Para problemas avanzados, considere consultar a un experto en Bootstrap y Blazor.

6. **Licencia**: Este framework es de uso libre para ser utilizado con el sistema de Gestión de ID.

7. **Soporte**: Para soporte, contactar al equipo de desarrollo a través de los canales internos.

---

## ?? Ejemplos Prácticos

### Ejemplo 1: Crear un Panel Filtrable

```razor
<!-- Home.razor -->
<div class="app-gestor-documentos">
    <!-- Panel de filtros -->
    <div class="app-panel-filtros">
        <div class="app-encabezado-panel">
            <h5>Filtros de Búsqueda</h5>
        </div>
        <div class="app-cuerpo-panel">
            <div class="row g-3">
                <div class="col-lg-3 col-md-6">
                    <label class="form-label">Fecha</label>
                    <InputText @bind-Value="filtro1" class="form-control" type="date"/>
                </div>
                <div class="col-lg-3 col-md-6">
                    <label class="form-label">Descripción</label>
                    <InputText @bind-Value="filtro2" class="form-control"/>
                </div>
                <div class="col-lg-3 col-md-6 d-flex align-items-end">
                    <button class="btn btn-primary app-boton-buscar w-100">Buscar</button>
                </div>
            </div>
        </div>
    </div>

    <!-- Sección de resultados -->
    <div class="app-seccion-resultados">
        <div class="app-encabezado-resultados">
            <h5>Resultados</h5>
        </div>
        <div class="app-contenedor-tabla">
            <table class="table table-hover table-bordered">
                <thead>
                    <tr>
                        <th>Fecha</th>
                        <th>Descripción</th>
                        <th>Estado</th>
                        <th>Acciones</th>
                    </tr>
                </thead>
                <tbody>
                    <tr>
                        <td>2024-01-15</td>
                        <td>Plano Edificio</td>
                        <td><span class="badge bg-success">Aprobado</span></td>
                        <td>
                            <button class="btn btn-sm btn-outline-primary">Editar</button>
                            <button class="btn btn-sm btn-danger">Eliminar</button>
                        </td>
                    </tr>
                </tbody>
            </table>
        </div>
    </div>
</div>
```

### Ejemplo 2: Usar la Barra Superior

```razor
<!-- TopRow.razor -->
<div class="app-barra-superior">
    <button class="app-btn-agregar" @onclick="Agregar">
        + Agregar plano
    </button>
    
    <div class="app-usuario-box">
        Usuario Actual
    </div>
    
    <a class="app-btn-salir" href="">
        Cerrar sesión
    </a>
</div>
```

### Ejemplo 3: Responsive en Diferentes Tamaños

```html
<!-- Automáticamente se adapta según el breakpoint -->

<!-- MÓVIL (< 641px): Estructura vertical -->
<!-- Menú hamburguesa activo
     Barra lateral oculta
     Contenido a pantalla completa
     Filtros en 1 columna -->

<!-- TABLET (641px - 1099px): Transición -->
<!-- Menú hamburguesa desactivo
     Barra lateral visible pero compacta
     Filtros en 2 columnas (col-md-6) -->

<!-- DESKTOP (? 1100px): Interfaz completa -->
<!-- Barra lateral fija a la izquierda (180px)
     Contenido flexible a la derecha
     Filtros en una sola fila (col-lg-3) -->
```

---

## ?? Troubleshooting Común

### Problema: Las clases no se aplican

**Solución**: Verifica que:
1. El framework.css está importado en App.razor
2. Usas nombres de clases con prefijo `.app-`
3. Los nombres están en kebab-case (guiones, no espacios)

### Problema: Los estilos se superponen con Bootstrap

**Solución**: El framework está diseñado para complementar Bootstrap, no reemplazarlo. Si hay conflictos:
1. Verifica que framework.css se importa DESPUÉS de bootstrap.min.css
2. Usa clases específicas del framework (.app-*) en lugar de clases genéricas

### Problema: Responsive no funciona en móvil

**Solución**: Verifica en App.razor que tienes el viewport meta tag:
```html
<meta name="viewport" content="width=device-width, initial-scale=1.0" />
```

### Problema: Grid/Columnas no se distribuyen correctamente

**Solución**: Asegúrate de:
1. Usar `.row` como contenedor de columnas
2. Usar `.col-lg-X` para desktop y `.col-md-X` para tablet
3. El total de columnas sea 12 o usar `flex: 1 1 auto` en módulos personalizados

---

## ?? Notas Técnicas para Desarrolladores

1. **Importante**: Este framework está diseñado para desarrollarse sobre la base de Bootstrap. Asegúrese de tener Bootstrap correctamente referenciado en su proyecto.

2. **Compatibilidad**: Verificado con las últimas versiones estables de Bootstrap y .NET Blazor.

3. **Íconos**: Para los íconos de Bootstrap, asegúrese de incluir la referencia a Bootstrap Icons si se utilizan en el proyecto.

4. **Documentación**: Consulte los comentarios en el código y esta documentación para comprender la estructura y el uso.

5. **Asesoría**: Para problemas avanzados, considere consultar a un experto en Bootstrap y Blazor.

6. **Licencia**: Este framework es de uso libre para ser utilizado con el sistema de Gestión de ID.

7. **Soporte**: Para soporte, contactar al equipo de desarrollo a través de los canales internos.

---

## ?? Ejemplos Prácticos

### Ejemplo 1: Crear un Panel Filtrable

```razor
<!-- Home.razor -->
<div class="app-gestor-documentos">
    <!-- Panel de filtros -->
    <div class="app-panel-filtros">
        <div class="app-encabezado-panel">
            <h5>Filtros de Búsqueda</h5>
        </div>
        <div class="app-cuerpo-panel">
            <div class="row g-3">
                <div class="col-lg-3 col-md-6">
                    <label class="form-label">Fecha</label>
                    <InputText @bind-Value="filtro1" class="form-control" type="date"/>
                </div>
                <div class="col-lg-3 col-md-6">
                    <label class="form-label">Descripción</label>
                    <InputText @bind-Value="filtro2" class="form-control"/>
                </div>
                <div class="col-lg-3 col-md-6 d-flex align-items-end">
                    <button class="btn btn-primary app-boton-buscar w-100">Buscar</button>
                </div>
            </div>
        </div>
    </div>

    <!-- Sección de resultados -->
    <div class="app-seccion-resultados">
        <div class="app-encabezado-resultados">
            <h5>Resultados</h5>
        </div>
        <div class="app-contenedor-tabla">
            <table class="table table-hover table-bordered">
                <thead>
                    <tr>
                        <th>Fecha</th>
                        <th>Descripción</th>
                        <th>Estado</th>
                        <th>Acciones</th>
                    </tr>
                </thead>
                <tbody>
                    <tr>
                        <td>2024-01-15</td>
                        <td>Plano Edificio</td>
                        <td><span class="badge bg-success">Aprobado</span></td>
                        <td>
                            <button class="btn btn-sm btn-outline-primary">Editar</button>
                            <button class="btn btn-sm btn-danger">Eliminar</button>
                        </td>
                    </tr>
                </tbody>
            </table>
        </div>
    </div>
</div>
```

### Ejemplo 2: Usar la Barra Superior

```razor
<!-- TopRow.razor -->
<div class="app-barra-superior">
    <button class="app-btn-agregar" @onclick="Agregar">
        + Agregar plano
    </button>
    
    <div class="app-usuario-box">
        Usuario Actual
    </div>
    
    <a class="app-btn-salir" href="">
        Cerrar sesión
    </a>
</div>
```

### Ejemplo 3: Responsive en Diferentes Tamaños

```html
<!-- Automáticamente se adapta según el breakpoint -->

<!-- MÓVIL (< 641px): Estructura vertical -->
<!-- Menú hamburguesa activo
     Barra lateral oculta
     Contenido a pantalla completa
     Filtros en 1 columna -->

<!-- TABLET (641px - 1099px): Transición -->
<!-- Menú hamburguesa desactivo
     Barra lateral visible pero compacta
     Filtros en 2 columnas (col-md-6) -->

<!-- DESKTOP (? 1100px): Interfaz completa -->
<!-- Barra lateral fija a la izquierda (180px)
     Contenido flexible a la derecha
     Filtros en una sola fila (col-lg-3) -->
```

---

## ?? Troubleshooting Común

### Problema: Las clases no se aplican

**Solución**: Verifica que:
1. El framework.css está importado en App.razor
2. Usas nombres de clases con prefijo `.app-`
3. Los nombres están en kebab-case (guiones, no espacios)

### Problema: Los estilos se superponen con Bootstrap

**Solución**: El framework está diseñado para complementar Bootstrap, no reemplazarlo. Si hay conflictos:
1. Verifica que framework.css se importa DESPUÉS de bootstrap.min.css
2. Usa clases específicas del framework (.app-*) en lugar de clases genéricas

### Problema: Responsive no funciona en móvil

**Solución**: Verifica en App.razor que tienes el viewport meta tag:
```html
<meta name="viewport" content="width=device-width, initial-scale=1.0" />
```

### Problema: Grid/Columnas no se distribuyen correctamente

**Solución**: Asegúrate de:
1. Usar `.row` como contenedor de columnas
2. Usar `.col-lg-X` para desktop y `.col-md-X` para tablet
3. El total de columnas sea 12 o usar `flex: 1 1 auto` en módulos personalizados

---

## ?? Notas Técnicas para Desarrolladores

1. **Importante**: Este framework está diseñado para desarrollarse sobre la base de Bootstrap. Asegúrese de tener Bootstrap correctamente referenciado en su proyecto.

2. **Compatibilidad**: Verificado con las últimas versiones estables de Bootstrap y .NET Blazor.

3. **Íconos**: Para los íconos de Bootstrap, asegúrese de incluir la referencia a Bootstrap Icons si se utilizan en el proyecto.

4. **Documentación**: Consulte los comentarios en el código y esta documentación para comprender la estructura y el uso.

5. **Asesoría**: Para problemas avanzados, considere consultar a un experto en Bootstrap y Blazor.

6. **Licencia**: Este framework es de uso libre para ser utilizado con el sistema de Gestión de ID.

7. **Soporte**: Para soporte, contactar al equipo de desarrollo a través de los canales internos.

---

## ?? Ejemplos Prácticos

### Ejemplo 1: Crear un Panel Filtrable

```razor
<!-- Home.razor -->
<div class="app-gestor-documentos">
    <!-- Panel de filtros -->
    <div class="app-panel-filtros">
        <div class="app-encabezado-panel">
            <h5>Filtros de Búsqueda</h5>
        </div>
        <div class="app-cuerpo-panel">
            <div class="row g-3">
                <div class="col-lg-3 col-md-6">
                    <label class="form-label">Fecha</label>
                    <InputText @bind-Value="filtro1" class="form-control" type="date"/>
                </div>
                <div class="col-lg-3 col-md-6">
                    <label class="form-label">Descripción</label>
                    <InputText @bind-Value="filtro2" class="form-control"/>
                </div>
                <div class="col-lg-3 col-md-6 d-flex align-items-end">
                    <button class="btn btn-primary app-boton-buscar w-100">Buscar</button>
                </div>
            </div>
        </div>
    </div>

    <!-- Sección de resultados -->
    <div class="app-seccion-resultados">
        <div class="app-encabezado-resultados">
            <h5>Resultados</h5>
        </div>
        <div class="app-contenedor-tabla">
            <table class="table table-hover table-bordered">
                <thead>
                    <tr>
                        <th>Fecha</th>
                        <th>Descripción</th>
                        <th>Estado</th>
                        <th>Acciones</th>
                    </tr>
                </thead>
                <tbody>
                    <tr>
                        <td>2024-01-15</td>
                        <td>Plano Edificio</td>
                        <td><span class="badge bg-success">Aprobado</span></td>
                        <td>
                            <button class="btn btn-sm btn-outline-primary">Editar</button>
                            <button class="btn btn-sm btn-danger">Eliminar</button>
                        </td>
                    </tr>
                </tbody>
            </table>
        </div>
    </div>
</div>
```

### Ejemplo 2: Usar la Barra Superior

```razor
<!-- TopRow.razor -->
<div class="app-barra-superior">
    <button class="app-btn-agregar" @onclick="Agregar">
        + Agregar plano
    </button>
    
    <div class="app-usuario-box">
        Usuario Actual
    </div>
    
    <a class="app-btn-salir" href="">
        Cerrar sesión
    </a>
</div>
```

### Ejemplo 3: Responsive en Diferentes Tamaños

```html
<!-- Automáticamente se adapta según el breakpoint -->

<!-- MÓVIL (< 641px): Estructura vertical -->
<!-- Menú hamburguesa activo
     Barra lateral oculta
     Contenido a pantalla completa
     Filtros en 1 columna -->

<!-- TABLET (641px - 1099px): Transición -->
<!-- Menú hamburguesa desactivo
     Barra lateral visible pero compacta
     Filtros en 2 columnas (col-md-6) -->

<!-- DESKTOP (? 1100px): Interfaz completa -->
<!-- Barra lateral fija a la izquierda (180px)
     Contenido flexible a la derecha
     Filtros en una sola fila (col-lg-3) -->
```

---

## ?? Troubleshooting Común

### Problema: Las clases no se aplican

**Solución**: Verifica que:
1. El framework.css está importado en App.razor
2. Usas nombres de clases con prefijo `.app-`
3. Los nombres están en kebab-case (guiones, no espacios)

### Problema: Los estilos se superponen con Bootstrap

**Solución**: El framework está diseñado para complementar Bootstrap, no reemplazarlo. Si hay conflictos:
1. Verifica que framework.css se importa DESPUÉS de bootstrap.min.css
2. Usa clases específicas del framework (.app-*) en lugar de clases genéricas

### Problema: Responsive no funciona en móvil

**Solución**: Verifica en App.razor que tienes el viewport meta tag:
```html
<meta name="viewport" content="width=device-width, initial-scale=1.0" />
```

### Problema: Grid/Columnas no se distribuyen correctamente

**Solución**: Asegúrate de:
1. Usar `.row` como contenedor de columnas
2. Usar `.col-lg-X` para desktop y `.col-md-X` para tablet
3. El total de columnas sea 12 o usar `flex: 1 1 auto` en módulos personalizados

---

## ?? Notas Técnicas para Desarrolladores

1. **Importante**: Este framework está diseñado para desarrollarse sobre la base de Bootstrap. Asegúrese de tener Bootstrap correctamente referenciado en su proyecto.

2. **Compatibilidad**: Verificado con las últimas versiones estables de Bootstrap y .NET Blazor.

3. **Íconos**: Para los íconos de Bootstrap, asegúrese de incluir la referencia a Bootstrap Icons si se utilizan en el proyecto.

4. **Documentación**: Consulte los comentarios en el código y esta documentación para comprender la estructura y el uso.

5. **Asesoría**: Para problemas avanzados, considere consultar a un experto en Bootstrap y Blazor.

6. **Licencia**: Este framework es de uso libre para ser utilizado con el sistema de Gestión de ID.

7. **Soporte**: Para soporte, contactar al equipo de desarrollo a través de los canales internos.

---

## ?? Ejemplos Prácticos

### Ejemplo 1: Crear un Panel Filtrable

```razor
<!-- Home.razor -->
<div class="app-gestor-documentos">
    <!-- Panel de filtros -->
    <div class="app-panel-filtros">
        <div class="app-encabezado-panel">
            <h5>Filtros de Búsqueda</h5>
        </div>
        <div class="app-cuerpo-panel">
            <div class="row g-3">
                <div class="col-lg-3 col-md-6">
                    <label class="form-label">Fecha</label>
                    <InputText @bind-Value="filtro1" class="form-control" type="date"/>
                </div>
                <div class="col-lg-3 col-md-6">
                    <label class="form-label">Descripción</label>
                    <InputText @bind-Value="filtro2" class="form-control"/>
                </div>
                <div class="col-lg-3 col-md-6 d-flex align-items-end">
                    <button class="btn btn-primary app-boton-buscar w-100">Buscar</button>
                </div>
            </div>
        </div>
    </div>

    <!-- Sección de resultados -->
    <div class="app-seccion-resultados">
        <div class="app-encabezado-resultados">
            <h5>Resultados</h5>
        </div>
        <div class="app-contenedor-tabla">
            <table class="table table-hover table-bordered">
                <thead>
                    <tr>
                        <th>Fecha</th>
                        <th>Descripción</th>
                        <th>Estado</th>
                        <th>Acciones</th>
                    </tr>
                </thead>
                <tbody>
                    <tr>
                        <td>2024-01-15</td>
                        <td>Plano Edificio</td>
                        <td><span class="badge bg-success">Aprobado</span></td>
                        <td>
                            <button class="btn btn-sm btn-outline-primary">Editar</button>
                            <button class="btn btn-sm btn-danger">Eliminar</button>
                        </td>
                    </tr>
                </tbody>
            </table>
        </div>
    </div>
</div>
```

### Ejemplo 2: Usar la Barra Superior

```razor
<!-- TopRow.razor -->
<div class="app-barra-superior">
    <button class="app-btn-agregar" @onclick="Agregar">
        + Agregar plano
    </button>
    
    <div class="app-usuario-box">
        Usuario Actual
    </div>
    
    <a class="app-btn-salir" href="">
        Cerrar sesión
    </a>
</div>
```

### Ejemplo 3: Responsive en Diferentes Tamaños

```html
<!-- Automáticamente se adapta según el breakpoint -->

<!-- MÓVIL (< 641px): Estructura vertical -->
<!-- Menú hamburguesa activo
     Barra lateral oculta
     Contenido a pantalla completa
     Filtros en 1 columna -->

<!-- TABLET (641px - 1099px): Transición -->
<!-- Menú hamburguesa desactivo
     Barra lateral visible pero compacta
     Filtros en 2 columnas (col-md-6) -->

<!-- DESKTOP (? 1100px): Interfaz completa -->
<!-- Barra lateral fija a la izquierda (180px)
     Contenido flexible a la derecha
     Filtros en una sola fila (col-lg-3) -->
```

---

## ?? Troubleshooting Común

### Problema: Las clases no se aplican

**Solución**: Verifica que:
1. El framework.css está importado en App.razor
2. Usas nombres de clases con prefijo `.app-`
3. Los nombres están en kebab-case (guiones, no espacios)

### Problema: Los estilos se superponen con Bootstrap

**Solución**: El framework está diseñado para complementar Bootstrap, no reemplazarlo. Si hay conflictos:
1. Verifica que framework.css se importa DESPUÉS de bootstrap.min.css
2. Usa clases específicas del framework (.app-*) en lugar de clases genéricas

### Problema: Responsive no funciona en móvil

**Solución**: Verifica en App.razor que tienes el viewport meta tag:
```html
<meta name="viewport" content="width=device-width, initial-scale=1.0" />
```

### Problema: Grid/Columnas no se distribuyen correctamente

**Solución**: Asegúrate de:
1. Usar `.row` como contenedor de columnas
2. Usar `.col-lg-X` para desktop y `.col-md-X` para tablet
3. El total de columnas sea 12 o usar `flex: 1 1 auto` en módulos personalizados

---

## ?? Notas Técnicas para Desarrolladores

1. **Importante**: Este framework está diseñado para desarrollarse sobre la base de Bootstrap. Asegúrese de tener Bootstrap correctamente referenciado en su proyecto.

2. **Compatibilidad**: Verificado con las últimas versiones estables de Bootstrap y .NET Blazor.

3. **Íconos**: Para los íconos de Bootstrap, asegúrese de incluir la referencia a Bootstrap Icons si se utilizan en el proyecto.

4. **Documentación**: Consulte los comentarios en el código y esta documentación para comprender la estructura y el uso.

5. **Asesoría**: Para problemas avanzados, considere consultar a un experto en Bootstrap y Blazor.

6. **Licencia**: Este framework es de uso libre para ser utilizado con el sistema de Gestión de ID.

7. **Soporte**: Para soporte, contactar al equipo de desarrollo a través de los canales internos.

---

## ?? Ejemplos Prácticos

### Ejemplo 1: Crear un Panel Filtrable

```razor
<!-- Home.razor -->
<div class="app-gestor-documentos">
    <!-- Panel de filtros -->
    <div class="app-panel-filtros">
        <div class="app-encabezado-panel">
            <h5>Filtros de Búsqueda</h5>
        </div>
        <div class="app-cuerpo-panel">
            <div class="row g-3">
                <div class="col-lg-3 col-md-6">
                    <label class="form-label">Fecha</label>
                    <InputText @bind-Value="filtro1" class="form-control" type="date"/>
                </div>
                <div class="col-lg-3 col-md-6">
                    <label class="form-label">Descripción</label>
                    <InputText @bind-Value="filtro2" class="form-control"/>
                </div>
                <div class="col-lg-3 col-md-6 d-flex align-items-end">
                    <button class="btn btn-primary app-boton-buscar w-100">Buscar</button>
                </div>
            </div>
        </div>
    </div>

    <!-- Sección de resultados -->
    <div class="app-seccion-resultados">
        <div class="app-encabezado-resultados">
            <h5>Resultados</h5>
        </div>
        <div class="app-contenedor-tabla">
            <table class="table table-hover table-bordered">
                <thead>
                    <tr>
                        <th>Fecha</th>
                        <th>Descripción</th>
                        <th>Estado</th>
                        <th>Acciones</th>
                    </tr>
                </thead>
                <tbody>
                    <tr>
                        <td>2024-01-15</td>
                        <td>Plano Edificio</td>
                        <td><span class="badge bg-success">Aprobado</span></td>
                        <td>
                            <button class="btn btn-sm btn-outline-primary">Editar</button>
                            <button class="btn btn-sm btn-danger">Eliminar</button>
                        </td>
                    </tr>
                </tbody>
            </table>
        </div>
    </div>
</div>
```

### Ejemplo 2: Usar la Barra Superior

```razor
<!-- TopRow.razor -->
<div class="app-barra-superior">
    <button class="app-btn-agregar" @onclick="Agregar">
        + Agregar plano
    </button>
    
    <div class="app-usuario-box">
        Usuario Actual
    </div>
    
    <a class="app-btn-salir" href="">
        Cerrar sesión
    </a>
</div>
```

### Ejemplo 3: Responsive en Diferentes Tamaños

```html
<!-- Automáticamente se adapta según el breakpoint -->

<!-- MÓVIL (< 641px): Estructura vertical -->
<!-- Menú hamburguesa activo
     Barra lateral oculta
     Contenido a pantalla completa
     Filtros en 1 columna -->

<!-- TABLET (641px - 1099px): Transición -->
<!-- Menú hamburguesa desactivo
     Barra lateral visible pero compacta
     Filtros en 2 columnas (col-md-6) -->

<!-- DESKTOP (? 1100px): Interfaz completa -->
<!-- Barra lateral fija a la izquierda (180px)
     Contenido flexible a la derecha
     Filtros en una sola fila (col-lg-3) -->
```

---

## ?? Troubleshooting Común

### Problema: Las clases no se aplican

**Solución**: Verifica que:
1. El framework.css está importado en App.razor
2. Usas nombres de clases con prefijo `.app-`
3. Los nombres están en kebab-case (guiones, no espacios)

### Problema: Los estilos se superponen con Bootstrap

**Solución**: El framework está diseñado para complementar Bootstrap, no reemplazarlo. Si hay conflictos:
1. Verifica que framework.css se importa DESPUÉS de bootstrap.min.css
2. Usa clases específicas del framework (.app-*) en lugar de clases genéricas

### Problema: Responsive no funciona en móvil

**Solución**: Verifica en App.razor que tienes el viewport meta tag:
```html
<meta name="viewport" content="width=device-width, initial-scale=1.0" />
```

### Problema: Grid/Columnas no se distribuyen correctamente

**Solución**: Asegúrate de:
1. Usar `.row` como contenedor de columnas
2. Usar `.col-lg-X` para desktop y `.col-md-X` para tablet
3. El total de columnas sea 12 o usar `flex: 1 1 auto` en módulos personalizados

---

## ?? Notas Técnicas para Desarrolladores

1. **Importante**: Este framework está diseñado para desarrollarse sobre la base de Bootstrap. Asegúrese de tener Bootstrap correctamente referenciado en su proyecto.

2. **Compatibilidad**: Verificado con las últimas versiones estables de Bootstrap y .NET Blazor.

3. **Íconos**: Para los íconos de Bootstrap, asegúrese de incluir la referencia a Bootstrap Icons si se utilizan en el proyecto.

4. **Documentación**: Consulte los comentarios en el código y esta documentación para comprender la estructura y el uso.

5. **Asesoría**: Para problemas avanzados, considere consultar a un experto en Bootstrap y Blazor.

6. **Licencia**: Este framework es de uso libre para ser utilizado con el sistema de Gestión de ID.

7. **Soporte**: Para soporte, contactar al equipo de desarrollo a través de los canales internos.

---

## ?? Ejemplos Prácticos

### Ejemplo 1: Crear un Panel Filtrable

```razor
<!-- Home.razor -->
<div class="app-gestor-documentos">
    <!-- Panel de filtros -->
    <div class="app-panel-filtros">
        <div class="app-encabezado-panel">
            <h5>Filtros de Búsqueda</h5>
        </div>
        <div class="app-cuerpo-panel">
            <div class="row g-3">
                <div class="col-lg-3 col-md-6">
                    <label class="form-label">Fecha</label>
                    <InputText @bind-Value="filtro1" class="form-control" type="date"/>
                </div>
                <div class="col-lg-3 col-md-6">
                    <label class="form-label">Descripción</label>
                    <InputText @bind-Value="filtro2" class="form-control"/>
                </div>
                <div class="col-lg-3 col-md-6 d-flex align-items-end">
                    <button class="btn btn-primary app-boton-buscar w-100">Buscar</button>
                </div>
            </div>
        </div>
    </div>

    <!-- Sección de resultados -->
    <div class="app-seccion-resultados">
        <div class="app-encabezado-resultados">
            <h5>Resultados</h5>
        </div>
        <div class="app-contenedor-tabla">
            <table class="table table-hover table-bordered">
                <thead>
                    <tr>
                        <th>Fecha</th>
                        <th>Descripción</th>
                        <th>Estado</th>
                        <th>Acciones</th>
                    </tr>
                </thead>
                <tbody>
                    <tr>
                        <td>2024-01-15</td>
                        <td>Plano Edificio</td>
                        <td><span class="badge bg-success">Aprobado</span></td>
                        <td>
                            <button class="btn btn-sm btn-outline-primary">Editar</button>
                            <button class="btn btn-sm btn-danger">Eliminar</button>
                        </td>
                    </tr>
                </tbody>
            </table>
        </div>
    </div>
</div>
```

### Ejemplo 2: Usar la Barra Superior

```razor
<!-- TopRow.razor -->
<div class="app-barra-superior">
    <button class="app-btn-agregar" @onclick="Agregar">
        + Agregar plano
    </button>
    
    <div class="app-usuario-box">
        Usuario Actual
    </div>
    
    <a class="app-btn-salir" href="">
        Cerrar sesión
    </a>
</div>
```

### Ejemplo 3: Responsive en Diferentes Tamaños

```html
<!-- Automáticamente se adapta según el breakpoint -->

<!-- MÓVIL (< 641px): Estructura vertical -->
<!-- Menú hamburguesa activo
     Barra lateral oculta
     Contenido a pantalla completa
     Filtros en 1 columna -->

<!-- TABLET (641px - 1099px): Transición -->
<!-- Menú hamburguesa desactivo
     Barra lateral visible pero compacta
     Filtros en 2 columnas (col-md-6) -->

<!-- DESKTOP (? 1100px): Interfaz completa -->
<!-- Barra lateral fija a la izquierda (180px)
     Contenido flexible a la derecha
     Filtros en una sola fila (col-lg-3) -->
```

---

## ?? Troubleshooting Común

### Problema: Las clases no se aplican

**Solución**: Verifica que:
1. El framework.css está importado en App.razor
2. Usas nombres de clases con prefijo `.app-`
3. Los nombres están en kebab-case (guiones, no espacios)

### Problema: Los estilos se superponen con Bootstrap

**Solución**: El framework está diseñado para complementar Bootstrap, no reemplazarlo. Si hay conflictos:
1. Verifica que framework.css se importa DESPUÉS de bootstrap.min.css
2. Usa clases específicas del framework (.app-*) en lugar de clases genéricas

### Problema: Responsive no funciona en móvil

**Solución**: Verifica en App.razor que tienes el viewport meta tag:
```html
<meta name="viewport" content="width=device-width, initial-scale=1.0" />
```

### Problema: Grid/Columnas no se distribuyen correctamente

**Solución**: Asegúrate de:
1. Usar `.row` como contenedor de columnas
2. Usar `.col-lg-X` para desktop y `.col-md-X` para tablet
3. El total de columnas sea 12 o usar `flex: 1 1 auto` en módulos personalizados

---

## ?? Notas Técnicas para Desarrolladores

1. **Importante**: Este framework está diseñado para desarrollarse sobre la base de Bootstrap. Asegúrese de tener Bootstrap correctamente referenciado en su proyecto.

2. **Compatibilidad**: Verificado con las últimas versiones estables de Bootstrap y .NET Blazor.

3. **Íconos**: Para los íconos de Bootstrap, asegúrese de incluir la referencia a Bootstrap Icons si se utilizan en el proyecto.

4. **Documentación**: Consulte los comentarios en el código y esta documentación para comprender la estructura y el uso.

5. **Asesoría**: Para problemas avanzados, considere consultar a un experto en Bootstrap y Blazor.

6. **Licencia**: Este framework es de uso libre para ser utilizado con el sistema de Gestión de ID.

7. **Soporte**: Para soporte, contactar al equipo de desarrollo a través de los canales internos.

---
