class Auto {
    velocidad = 0; // Propiedad privada 

    constructor(marca, modelo, año) {
        this.marca = marca;
        this.modelo = modelo;
        this.año = año;
    }

    acelerar() {
        this.velocidad += 10;
        console.log(`El auto ha acelerado. Velocidad actual: ${this.velocidad} km/h.`);
    }

    obtenerVelocidad() {
        return this.velocidad;
    }
}


console.log(`La velocidad actual del auto es: ${auto1.obtenerVelocidad()} km/h.`);


class AutoDeportivo extends Auto {
    constructor(marca, modelo, año, velocidadMax) {
        super(marca, modelo, año);
        this.velocidadMax = velocidadMax;
    }

    mostrarInfo() {
        console.log(`🔥 Deportivo: ${this.marca} ${this.modelo} (${this.año}) - ${this.velocidadMax} km/h`);
    }
}

let auto2 = new Auto("Ford", "Fiesta", 2018);
let deportivo = new AutoDeportivo("Ferrari", "488 GTB", 2020, 330);

auto2.mostrarInfo();
deportivo.mostrarInfo();