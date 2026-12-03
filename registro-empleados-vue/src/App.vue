```vue
<script setup lang="ts">import { ref, onMounted, computed } from 'vue'

interface Empleado {
  id: number
  nombre: string
  apellido: string
  correo: string
  telefono: string | null
  puesto: string | null
  departamento: string | null
  salario: number
}

const API = '/api/empleados'

const empleados = ref<Empleado[]>([])
const cargando = ref(false)
const mensaje = ref('')
const error = ref('')
const editando = ref(false)
const empleadoId = ref<number | null>(null)

const formulario = ref({
  nombre: '',
  apellido: '',
  correo: '',
  telefono: '',
  puesto: '',
  departamento: '',
  salario: 0,
})

const totalEmpleados = computed(() => empleados.value.length)

async function cargarEmpleados() {
  cargando.value = true
  error.value = ''

  try {
    const respuesta = await fetch(API)

    if (!respuesta.ok) throw new Error('No se pudieron consultar los empleados')

    empleados.value = await respuesta.json()
  } catch (e) {
    error.value = 'No se pudo conectar con la API. Verifica que esté ejecutándose.'
  } finally {
    cargando.value = false
  }
}

function limpiarFormulario() {
  formulario.value = {
    nombre: '',
    apellido: '',
    correo: '',
    telefono: '',
    puesto: '',
    departamento: '',
    salario: 0,
  }

  editando.value = false
  empleadoId.value = null
}

async function guardarEmpleado() {
  mensaje.value = ''
  error.value = ''

  try {
    const empleado = {
      Nombre: formulario.value.nombre,
      Apellido: formulario.value.apellido,
      Correo: formulario.value.correo,
      Telefono: formulario.value.telefono || null,
      Puesto: formulario.value.puesto || null,
      Departamento: formulario.value.departamento || null,
      Salario: Number(formulario.value.salario),
    }

    const respuesta = await fetch(
      editando.value ? `${API}/${empleadoId.value}` : API,
      {
        method: editando.value ? 'PUT' : 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(empleado),
      },
    )

    if (!respuesta.ok) throw new Error('No se pudo guardar el empleado')

    mensaje.value = editando.value
      ? 'Empleado actualizado correctamente'
      : 'Empleado registrado correctamente'

    limpiarFormulario()
    await cargarEmpleados()
  } catch (e) {
    error.value = e instanceof Error ? e.message : 'Ocurrió un error'
  }
}

function editarEmpleado(empleado: Empleado) {
  empleadoId.value = empleado.id
  editando.value = true

  formulario.value = {
    nombre: empleado.nombre,
    apellido: empleado.apellido,
    correo: empleado.correo,
    telefono: empleado.telefono || '',
    puesto: empleado.puesto || '',
    departamento: empleado.departamento || '',
    salario: empleado.salario,
  }

  window.scrollTo({ top: 0, behavior: 'smooth' })
}

async function eliminarEmpleado(id: number) {
  if (!confirm('¿Estás seguro de eliminar este empleado?')) return

  try {
    const respuesta = await fetch(`${API}/${id}`, { method: 'DELETE' })

    if (!respuesta.ok) throw new Error('No se pudo eliminar el empleado')

    mensaje.value = 'Empleado eliminado correctamente'
    await cargarEmpleados()
  } catch (e) {
    error.value = e instanceof Error ? e.message : 'Ocurrió un error'
  }
}

onMounted(cargarEmpleados)</script>

<template>
    <div class="app">
        <header class="header">
            <div class="brand">
                <div class="brand-icon">E</div>
                <div>
                    <h1>Employee<span>Hub</span></h1>
                    <p>Sistema de gestión de empleados</p>
                </div>
            </div>
            <span class="status"><i></i> Sistema conectado</span>
        </header>

        <main class="container">
            <section class="welcome">
                <div>
                    <span class="eyebrow">PANEL DE ADMINISTRACIÓN</span>
                    <h2>Registro de empleados</h2>
                    <p>Administra la información de tu equipo de trabajo desde un solo lugar.</p>
                </div>
                <div class="total-card">
                    <span>Total de empleados</span>
                    <strong>{{ totalEmpleados }}</strong>
                    <small>Registros en el sistema</small>
                </div>
            </section>

            <div v-if="mensaje" class="alert success">{{ mensaje }}</div>
            <div v-if="error" class="alert danger">{{ error }}</div>

            <section class="form-card">
                <div class="section-heading">
                    <div>
                        <span class="eyebrow">GESTIÓN DE PERSONAL</span>
                        <h3>{{ editando ? 'Editar empleado' : 'Registrar nuevo empleado' }}</h3>
                    </div>
                    <span class="badge">{{ editando ? 'EDICIÓN' : 'NUEVO REGISTRO' }}</span>
                </div>

                <form @submit.prevent="guardarEmpleado">
                    <div class="form-grid">
                        <label>
                            Nombre
                            <input v-model="formulario.nombre" required placeholder="Nombre del empleado" />
                        </label>

                        <label>
                            Apellido
                            <input v-model="formulario.apellido" required placeholder="Apellido" />
                        </label>

                        <label>
                            Correo electrónico
                            <input v-model="formulario.correo" type="email" required placeholder="correo@ejemplo.com" />
                        </label>

                        <label>
                            Teléfono
                            <input v-model="formulario.telefono" placeholder="Número de teléfono" />
                        </label>

                        <label>
                            Puesto
                            <input v-model="formulario.puesto" placeholder="Ej. Desarrollador" />
                        </label>

                        <label>
                            Departamento
                            <input v-model="formulario.departamento" placeholder="Ej. Sistemas" />
                        </label>

                        <label>
                            Salario
                            <input v-model.number="formulario.salario" type="number" min="0" step="0.01" required />
                        </label>
                    </div>

                    <div class="form-actions">
                        <button v-if="editando" type="button" class="btn-secondary" @click="limpiarFormulario">
                            Cancelar
                        </button>
                        <button type="submit" class="btn-primary">
                            {{ editando ? 'Guardar cambios' : '+ Registrar empleado' }}
                        </button>
                    </div>
                </form>
            </section>

            <section class="table-card">
                <div class="section-heading">
                    <div>
                        <span class="eyebrow">BASE DE DATOS</span>
                        <h3>Directorio de empleados</h3>
                    </div>
                    <button class="btn-refresh" @click="cargarEmpleados">↻ Actualizar</button>
                </div>

                <div v-if="cargando" class="empty">Cargando empleados...</div>

                <div v-else-if="empleados.length === 0" class="empty">
                    No hay empleados registrados.
                </div>

                <div v-else class="table-wrapper">
                    <table>
                        <thead>
                            <tr>
                                <th>EMPLEADO</th>
                                <th>CORREO</th>
                                <th>TELÉFONO</th>
                                <th>PUESTO</th>
                                <th>DEPARTAMENTO</th>
                                <th>SALARIO</th>
                                <th>ACCIONES</th>
                            </tr>
                        </thead>
                        <tbody>
                            <tr v-for="empleado in empleados" :key="empleado.id">
                                <td>
                                    <strong>{{ empleado.nombre }} {{ empleado.apellido }}</strong>
                                    <small class="employee-id">ID: {{ empleado.id }}</small>
                                </td>
                                <td>{{ empleado.correo }}</td>
                                <td>{{ empleado.telefono || '—' }}</td>
                                <td>{{ empleado.puesto || '—' }}</td>
                                <td>{{ empleado.departamento || '—' }}</td>
                                <td>{{ Number(empleado.salario).toLocaleString('es-MX', { style: 'currency', currency: 'MXN' }) }}</td>
                                <td>
                                    <div class="actions">
                                        <button class="edit" @click="editarEmpleado(empleado)">Editar</button>
                                        <button class="delete" @click="eliminarEmpleado(empleado.id)">Eliminar</button>
                                    </div>
                                </td>
                            </tr>
                        </tbody>
                    </table>
                </div>
            </section>
        </main>

        <footer>
            Sistema de Registro de Empleados · Vue.js + Minimal APIs + Dapper + PostgreSQL
        </footer>
    </div>
</template>

<style>
    * {
        box-sizing: border-box;
    }

    body {
        margin: 0;
        font-family: Arial, sans-serif;
        background: #f3f6fb;
        color: #243247;
    }

    .app {
        min-height: 100vh;
    }

    .header {
        background: #142b49;
        color: white;
        padding: 19px 6%;
        display: flex;
        justify-content: space-between;
        align-items: center;
    }

    .brand {
        display: flex;
        align-items: center;
        gap: 12px;
    }

    .brand-icon {
        background: #3979d9;
        width: 43px;
        height: 43px;
        display: grid;
        place-items: center;
        border-radius: 12px;
        font-size: 23px;
        font-weight: bold;
    }

    .brand h1 {
        margin: 0;
        font-size: 22px;
    }

        .brand h1 span {
            color: #72a9ff;
        }

    .brand p {
        margin: 4px 0 0;
        color: #b8c8dc;
        font-size: 12px;
    }

    .status {
        font-size: 13px;
        color: #d5e4f6;
    }

        .status i {
            display: inline-block;
            width: 8px;
            height: 8px;
            background: #42d69a;
            border-radius: 50%;
            margin-right: 7px;
        }

    .container {
        max-width: 1450px;
        margin: auto;
        padding: 38px 5%;
    }

    .welcome {
        display: flex;
        justify-content: space-between;
        align-items: center;
        gap: 25px;
        margin-bottom: 28px;
    }

    .eyebrow {
        color: #5686c9;
        font-size: 10px;
        font-weight: bold;
        letter-spacing: 1.4px;
    }

    .welcome h2 {
        font-size: 30px;
        margin: 9px 0;
        color: #182f4c;
    }

    .welcome p {
        color: #7d899a;
        margin: 0;
        font-size: 14px;
    }

    .total-card, .form-card, .table-card {
        background: white;
        border: 1px solid #e5eaf1;
        border-radius: 12px;
        box-shadow: 0 4px 18px #253b5910;
    }

    .total-card {
        padding: 18px 25px;
        min-width: 190px;
    }

        .total-card span, .total-card small {
            display: block;
            color: #8390a1;
            font-size: 12px;
        }

        .total-card strong {
            display: block;
            font-size: 30px;
            color: #2866bd;
            margin: 5px 0;
        }

    .form-card, .table-card {
        padding: 26px;
        margin-bottom: 25px;
    }

    .section-heading {
        display: flex;
        justify-content: space-between;
        align-items: center;
        margin-bottom: 23px;
    }

        .section-heading h3 {
            margin: 7px 0 0;
            font-size: 19px;
            color: #203650;
        }

    .badge {
        background: #edf4ff;
        color: #3974c6;
        padding: 8px 12px;
        border-radius: 20px;
        font-size: 10px;
        font-weight: bold;
    }

    .form-grid {
        display: grid;
        grid-template-columns: repeat(3, 1fr);
        gap: 19px;
    }

    label {
        display: flex;
        flex-direction: column;
        gap: 8px;
        font-size: 12px;
        font-weight: bold;
        color: #52647a;
    }

    input {
        width: 100%;
        padding: 12px;
        border: 1px solid #dce3ed;
        border-radius: 7px;
        outline: none;
        font-size: 13px;
    }

        input:focus {
            border-color: #4d87d8;
            box-shadow: 0 0 0 3px #4d87d81a;
        }

    .form-actions {
        display: flex;
        justify-content: flex-end;
        gap: 10px;
        margin-top: 23px;
    }

    button {
        border: 0;
        cursor: pointer;
        border-radius: 7px;
        padding: 10px 16px;
        font-weight: bold;
    }

    .btn-primary {
        background: #286bc1;
        color: white;
    }

        .btn-primary:hover {
            background: #1d559c;
        }

    .btn-secondary {
        background: #edf0f5;
        color: #52647a;
    }

    .btn-refresh {
        background: #edf4ff;
        color: #2866bd;
    }

    .table-wrapper {
        overflow-x: auto;
    }

    table {
        border-collapse: collapse;
        width: 100%;
        white-space: nowrap;
    }

    th {
        background: #f5f7fb;
        color: #718096;
        font-size: 10px;
        text-align: left;
        padding: 14px 12px;
    }

    td {
        padding: 15px 12px;
        border-bottom: 1px solid #edf0f5;
        font-size: 12px;
        color: #53647a;
    }

        td strong {
            color: #263c57;
        }

    .employee-id {
        display: block;
        margin-top: 5px;
        color: #99a5b4;
        font-size: 10px;
    }

    .actions {
        display: flex;
        gap: 6px;
    }

    .edit {
        background: #eaf2ff;
        color: #2866bd;
        padding: 7px 10px;
        font-size: 11px;
    }

    .delete {
        background: #fff0f0;
        color: #d34c4c;
        padding: 7px 10px;
        font-size: 11px;
    }

    .empty {
        padding: 35px;
        text-align: center;
        color: #8290a3;
        font-size: 13px;
    }

    .alert {
        padding: 13px 16px;
        border-radius: 7px;
        margin-bottom: 18px;
        font-size: 13px;
    }

    .success {
        background: #e8f8f0;
        color: #16764b;
    }

    .danger {
        background: #fff0f0;
        color: #bd3434;
    }

    footer {
        text-align: center;
        color: #95a1b1;
        padding: 20px;
        font-size: 11px;
    }

    @media(max-width: 800px) {
        .form-grid {
            grid-template-columns: repeat(2, 1fr);
        }

        .welcome {
            align-items: flex-start;
            flex-direction: column;
        }
    }

    @media(max-width: 550px) {
        .form-grid {
            grid-template-columns: 1fr;
        }

        .header {
            padding: 16px 5%;
        }

        .status {
            font-size: 10px;
        }

        .container {
            padding: 25px 4%;
        }

        .form-card, .table-card {
            padding: 17px;
        }
    }
</style>
```