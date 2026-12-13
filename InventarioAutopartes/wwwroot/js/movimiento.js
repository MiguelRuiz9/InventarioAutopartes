// Registro de nota de ingreso / nota de salida (carrito de productos)
// Usa AJAX con jQuery para leer los productos y enviar la nota en formato JSON.

let productos = [];   // productos que llegan de la API
let detalle = [];     // productos agregados a la nota
const tipo = $('#tipo').val();

// 1. Cargar los productos desde la Web API (GET /api/productos)
$.getJSON('/api/productos', function (data) {
    productos = data;
    $('#producto').html('<option value="">-- Seleccione --</option>');
    data.forEach(function (p) {
        $('#producto').append($('<option>').val(p.productoId).text(p.codigo + ' - ' + p.nombre));
    });
});

// 2. Al elegir un producto se muestra su stock actual
$('#producto').on('change', function () {
    const p = productos.find(x => x.productoId == $(this).val());
    $('#stock').val(p ? p.stock : '');
});

// 3. Agregar el producto a la tabla
$('#btnAgregar').on('click', function () {
    const id = parseInt($('#producto').val());
    const cantidad = parseInt($('#cantidad').val());
    const p = productos.find(x => x.productoId === id);

    if (!p) { alert('Seleccione un producto.'); return; }
    if (!(cantidad > 0)) { alert('Ingrese una cantidad mayor a cero.'); return; }

    const existente = detalle.find(x => x.productoId === id);
    const nuevaCantidad = (existente ? existente.cantidad : 0) + cantidad;

    // En una salida no se puede sacar más de lo que hay
    if (tipo === 'SALIDA' && nuevaCantidad > p.stock) {
        alert('Stock insuficiente. Disponible: ' + p.stock);
        return;
    }

    if (existente) {
        existente.cantidad = nuevaCantidad;
    } else {
        detalle.push({ productoId: id, codigo: p.codigo, nombre: p.nombre, precio: p.precio, cantidad: cantidad });
    }

    $('#cantidad').val(1);
    mostrarDetalle();
});

// 4. Quitar un producto de la tabla
$('#tablaDetalle').on('click', '.quitar', function () {
    detalle.splice($(this).data('indice'), 1);
    mostrarDetalle();
});

// Dibuja la tabla y calcula el total
function mostrarDetalle() {
    const cuerpo = $('#tablaDetalle tbody').empty();
    let total = 0;

    detalle.forEach(function (d, i) {
        const subtotal = d.cantidad * d.precio;
        total += subtotal;
        cuerpo.append($('<tr>')
            .append($('<td>').text(d.codigo))
            .append($('<td>').text(d.nombre))
            .append($('<td class="text-end">').text(d.cantidad))
            .append($('<td class="text-end">').text(d.precio.toFixed(2)))
            .append($('<td class="text-end">').text(subtotal.toFixed(2)))
            .append($('<td class="text-end">').html('<button type="button" class="btn btn-sm btn-outline-danger quitar" data-indice="' + i + '"><i class="bi bi-trash"></i></button>')));
    });

    $('#total').text(total.toFixed(2));
}

// 5. Guardar: se envía la nota completa a la API (POST /api/movimientos)
$('#btnGuardar').on('click', function () {
    if (detalle.length === 0) { alert('Agregue al menos un producto.'); return; }

    const nota = {
        tipo: tipo,
        proveedorId: tipo === 'INGRESO' ? parseInt($('#proveedor').val()) || null : null,
        documento: $('#documento').val() || null,
        destino: $('#destino').val() || null,
        observacion: $('#observacion').val() || null,
        items: detalle.map(d => ({ productoId: d.productoId, cantidad: d.cantidad }))
    };

    if (tipo === 'INGRESO' && (!nota.proveedorId || !nota.documento)) {
        alert('Seleccione el proveedor e ingrese la guía o factura.');
        return;
    }
    if (tipo === 'SALIDA' && !nota.destino) {
        alert('Ingrese el destino de la salida.');
        return;
    }
    if (!confirm('¿Registrar la nota?')) return;

    $.ajax({
        url: '/api/movimientos',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify(nota),
        headers: { 'RequestVerificationToken': $('input[name="__RequestVerificationToken"]').val() },
        success: function (respuesta) {
            alert(respuesta.mensaje);
            window.location.href = '/Movimientos/Detalle/' + respuesta.movimientoId;
        },
        error: function (xhr) {
            alert(xhr.responseJSON && xhr.responseJSON.mensaje ? xhr.responseJSON.mensaje : 'No se pudo registrar la nota.');
        }
    });
});
