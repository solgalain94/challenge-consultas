<template>
  <div>
    <h2>Afiliados</h2>
    <div class="form-group" style="max-width: 240px">
      <label>Mostrar</label>
      <select v-model="mostrarInactivos" @change="cargar">
        <option :value="false">Solo activos</option>
        <option :value="true">Todos</option>
      </select>
    </div>
    <table v-if="afiliados.length">
      <thead>
        <tr>
          <th>#</th>
          <th>Nombre</th>
          <th>DNI</th>
          <th>Email</th>
          <th>Teléfono</th>
          <th>Plan</th>
          <th>Consultas Nutrición</th>
          <th>Bloqueado</th>
          <th>Acciones</th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="a in afiliados" :key="a.id" :style="!a.isActive ? 'background: #f7f7f7' : ''">
          <td>{{ a.id }}</td>
          <td>{{ a.nombreCompleto }}<span v-if="!a.isActive" style="color:#888; font-size:12px"> (inactivo)</span></td>
          <td>{{ a.dni }}</td>
          <td>{{ a.email }}</td>
          <td>{{ a.telefono }}</td>
          <td>{{ a.plan }}</td>
          <td>{{ a.consultasNutricion }} / {{ a.limiteNutricion }}</td>
          <td>
            <span v-if="a.bloqueado" style="color: #d32f2f; font-weight: 600">Sí</span>
            <span v-else style="color: #388e3c">No</span>
          </td>
          <td>
            <button v-if="a.isActive" class="btn-danger" @click="eliminar(a.id)">Eliminar</button>
            <button v-else class="btn-success" @click="reactivar(a.id)">Reactivar</button>
          </td>
        </tr>
      </tbody>
    </table>
    <p v-else>No hay afiliados registrados.</p>
  </div>
</template>

<script>
import { afiliadosApi } from '../services/api'

export default {
  name: 'AfiliadosList',
  data() {
    return {
      afiliados: [],
      mostrarInactivos: false
    }
  },
  async mounted() {
    await this.cargar()
  },
  methods: {
    async cargar() {
      try {
        const res = await afiliadosApi.getAll(this.mostrarInactivos)
        this.afiliados = res.data
      } catch (error) {
        alert(error.response?.data?.mensaje || 'Error al procesar la solicitud')
      }
    },
    async eliminar(id) {
      try {
        await afiliadosApi.delete(id)
        await this.cargar()
      } catch (error) {
        alert(error.response?.data?.mensaje || 'Error al procesar la solicitud')
      }
    },
    async reactivar(id) {
      try {
        await afiliadosApi.reactivar(id)
        await this.cargar()
      } catch (error) {
        alert(error.response?.data?.mensaje || 'Error al procesar la solicitud')
      }
    }
  }
}
</script>
