namespace MaquinaExpendedora

{
    public class Productos
    {
        private string nombre;
        private float costo;
        private int stock;

        public Productos(string nombre, float costo, int stock)
        {
            this.nombre = nombre;
            this.costo = costo;
            this.stock = stock;
        }

        public string NombreProductos => nombre;
        public float Precio => costo;
        public int Stock => stock;

        public string CompraProducto(int cantidad)
        {
            if (cantidad <= 0) return "La cantidad debe ser mayor a 0.";
            if (stock == 0) return $"El producto {nombre} está agotado.";
            if (cantidad > stock) return $"Stock insuficiente. Solo quedan {stock} disponibles.";

            stock -= cantidad;
            float total = cantidad * costo;
            return $"Compra exitosa: {cantidad} x {nombre}\nTotal a pagar: ${total:F2}";
        }

        public void Abastecer(int cantidad)
        {
            if (cantidad > 0) stock += cantidad;
        }
    }
}