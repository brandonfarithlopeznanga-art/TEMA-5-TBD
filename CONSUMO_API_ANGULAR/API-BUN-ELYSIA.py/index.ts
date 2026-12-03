import { cors } from '@elysiajs/cors';
import { Elysia, t } from 'elysia'
import { prisma } from './db'

const app = new Elysia({
    serve: {
        hostname: '127.0.0.1'
    }
}).use(cors({
    origin: [
        'http://localhost:4200',
        'http://127.0.0.1:4200'
    ]
}))

// =====================================
// RUTA PRINCIPAL
// =====================================
app.get('/', () => ({
    mensaje: 'API de productos funcionando correctamente',
    tecnologia: 'Bun + Elysia + Prisma + PostgreSQL',
    operaciones: ['GET', 'POST', 'PUT', 'DELETE']
}))

// =====================================
// 1. CONSULTAR TODOS LOS PRODUCTOS
// =====================================
app.get('/productos', async () => {
    return await prisma.producto.findMany()
})

// =====================================
// 2. CONSULTAR UN PRODUCTO POR ID
// =====================================
app.get('/productos/:id', async ({ params, set }) => {
    const id = Number(params.id)

    if (!Number.isInteger(id) || id <= 0) {
        set.status = 400
        return { mensaje: 'ID no válido' }
    }

    const producto = await prisma.producto.findUnique({
        where: { id }
    })

    if (!producto) {
        set.status = 404
        return { mensaje: 'Producto no encontrado' }
    }

    return producto
})

// =====================================
// 3. REGISTRAR UN PRODUCTO
// =====================================
app.post('/productos', async ({ body, set }) => {
    const producto = await prisma.producto.create({
        data: body
    })

    set.status = 201

    return {
        mensaje: 'Producto registrado correctamente',
        producto
    }
}, {
    body: t.Object({
        nombre: t.String(),
        precio: t.Number(),
        stock: t.Number()
    })
})

// =====================================
// 4. ACTUALIZAR UN PRODUCTO
// =====================================
app.put('/productos/:id', async ({ params, body, set }) => {
    const id = Number(params.id)

    if (!Number.isInteger(id) || id <= 0) {
        set.status = 400
        return { mensaje: 'ID no válido' }
    }

    const existente = await prisma.producto.findUnique({
        where: { id }
    })

    if (!existente) {
        set.status = 404
        return { mensaje: 'Producto no encontrado' }
    }

    const producto = await prisma.producto.update({
        where: { id },
        data: body
    })

    return {
        mensaje: 'Producto actualizado correctamente',
        producto
    }
}, {
    body: t.Object({
        nombre: t.String(),
        precio: t.Number(),
        stock: t.Number()
    })
})

// =====================================
// 5. ELIMINAR UN PRODUCTO
// =====================================
app.delete('/productos/:id', async ({ params, set }) => {
    const id = Number(params.id)

    if (!Number.isInteger(id) || id <= 0) {
        set.status = 400
        return { mensaje: 'ID no válido' }
    }

    const existente = await prisma.producto.findUnique({
        where: { id }
    })

    if (!existente) {
        set.status = 404
        return { mensaje: 'Producto no encontrado' }
    }

    await prisma.producto.delete({
        where: { id }
    })

    return {
        mensaje: 'Producto eliminado correctamente',
        id
    }
})

// =====================================
// INICIAR SERVIDOR
// =====================================
app.listen(3001)

console.log('API ejecutándose en http://127.0.0.1:3001')
