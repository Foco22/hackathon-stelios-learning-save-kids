# Ahorro Mágico - Juego Educativo

## Descripción
Un juego 2D educativo para niños que enseña hábitos de ahorro financiero mediante actividades diarias y toma de decisiones.

## Características Principales

### 💰 Sistema Económico
- **Ingresos diarios automáticos**: $100 por día
- **Ahorro obligatorio**: Mínimo 20% del ingreso
- **Gastos diarios esenciales**: Comida, educación, transporte, deporte, socialización
- **Intereses sobre ahorros**: 1% diario

### 🏃‍♂️ Jugabilidad
- **Movimiento 2D**: Explora diferentes zonas de la ciudad
- **Sistema de energía**: Las actividades consumen energía
- **Ciclo día/noche**: 24 minutos = 1 día completo (1 minuto = 1 hora)
- **Sistema de vidas**: 3 vidas, se pierden por malas decisiones

### 🗺️ Zonas del Mundo
1. **Zona Residencial**: Hogar y servicios básicos
2. **Zona Educativa**: Escuelas y bibliotecas
3. **Zona Comercial**: Tiendas y restaurantes  
4. **Zona Deportiva**: Gimnasios y parques
5. **Zona Financiera**: Bancos y asesores

### 📋 Actividades Diarias Requeridas
- 3 comidas (desayuno, almuerzo, cena)
- 2-3 horas de educación
- 1 hora de ejercicio
- Tiempo social obligatorio
- 8 horas de sueño

### 🎮 Mini-juegos Educativos
- **Planificador de presupuesto**: Aprende a distribuir gastos
- **Comparar precios**: Toma decisiones inteligentes
- **Metas financieras**: Planifica a largo plazo
- **Emergencias**: Maneja imprevistos con tu fondo de ahorro

## Controles

### Movimiento
- **WASD** o **Flechas**: Mover personaje
- **Click/Táctil**: Mover hacia posición
- **ESC**: Pausar juego

### Interacción
- Acércate a los edificios para interactuar
- Presiona **E** o haz click en los botones de acción
- Administra tu tiempo y energía sabiamente

## Reglas del Juego

### ✅ Para Ganar
- Completa todas las actividades diarias
- Ahorra mínimo el 20% de tus ingresos
- Mantén tus 3 vidas
- Alcanza metas semanales y mensuales

### ❌ Perder Vidas
- No ahorrar el 20% mínimo
- No comer por más de 12 horas (tiempo del juego)
- Agotar toda tu energía sin dormir
- Gastar todo tu dinero disponible

### 🏆 Recompensas
- **Completar día**: +1 vida
- **7 días seguidos**: Bonus especial
- **Mini-juegos**: Monedas extras
- **Metas de ahorro**: Desbloquea contenido

## Sistema de Progresión

### Checkpoints
- Guardado automático cada día al dormir
- Slots múltiples de guardado
- Progreso global con estadísticas

### Desbloqueos
- Nuevas zonas al progresar
- Mejores opciones de compra
- Mini-juegos adicionales
- Personalización de personaje

## Para Padres y Educadores

### Objetivos de Aprendizaje
- **Disciplina financiera**: Crear hábitos de ahorro
- **Planificación**: Equilibrar necesidades vs. deseos
- **Toma de decisiones**: Consecuencias de las elecciones
- **Responsabilidad**: Administrar recursos limitados

### Habilidades Desarrolladas
- Matemáticas básicas (presupuestos, porcentajes)
- Planificación temporal
- Priorización de tareas
- Pensamiento estratégico

## Requisitos Técnicos

### Mínimos
- Unity 2021.3 o superior
- Windows 10/macOS 10.14/Linux
- 4 GB RAM
- Tarjeta gráfica con soporte OpenGL 3.3

### Recomendados
- Unity 2022.3 LTS
- 8 GB RAM
- Tarjeta gráfica dedicada
- Pantalla táctil (opcional)

## Instalación

1. Descarga e instala Unity Hub
2. Importa el proyecto en Unity
3. Abre la escena `MainScene`
4. Presiona Play para comenzar

## Estructura del Proyecto

```
Assets/
├── Scripts/
│   ├── Player/          # Movimiento y estadísticas del jugador
│   ├── Economy/         # Sistema financiero y transacciones
│   ├── UI/              # Interfaz de usuario y HUD
│   ├── World/           # Zonas y generación del mundo
│   └── Minigames/       # Mini-juegos educativos
├── Scenes/              # Escenas del juego
├── Sprites/             # Gráficos 2D
├── Audio/               # Música y efectos de sonido
└── Prefabs/             # Objetos prefabricados
```

## Personalización

### Ajustar Dificultad
- Modifica `dailyIncome` en EconomicSystem
- Cambia `energyConsumptionRate` en PlayerMovement
- Ajusta `timeSpeed` en PlayerStats

### Contenido Adicional
- Agrega nuevas zonas en WorldGenerator
- Crea nuevos mini-juegos en la carpeta Minigames
- Personaliza sprites y audio

## Soporte y Contribuciones

Para reportar bugs o sugerir mejoras:
1. Revisa la documentación técnica
2. Prueba con diferentes configuraciones
3. Reporta problemas específicos con pasos detallados

## Licencia

Proyecto educativo de código abierto para uso en enseñanza financiera infantil.

---

**¡Diviértete aprendiendo a ahorrar! 💰🎮**