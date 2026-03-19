class auto {
    constructor(marca, modelo, año) {
        this.marca = marca;
        this.modelo = modelo;
        this.año = año;
    }

    mostrarInfo() {
        console.log(`Marca: ${this.marca}, Modelo: ${this.modelo}, Año: ${this.año}`);
    }
}

let auto1 = new auto("Ford", "Fiesta", 2018);
let auto2 = new auto("Toyota", "Corolla", 2022);

auto1.mostrarInfo();
auto2.mostrarInfo();


class AutoDeportivo extends auto {
    constructor(marca, modelo, año, velocidadMaxima) {
        super(marca, modelo, año);
        this.velocidadMaxima = velocidadMaxima;
    }

    mostrarVelocidad() {
        console.log(`La velocidad máxima del ${this.marca} ${this.modelo} es de ${this.velocidadMaxima} km/h.`);
    }
}

let deportivo = new AutoDeportivo("Ferrari", "488 GTB", 2020, 330);
deportivo.mostrarInfo();
deportivo.mostrarVelocidad();