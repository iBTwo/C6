<template>
  <div class="container">
    <h1>Hệ thống Đặt hàng</h1>
    <OrderForm @order-created="$refs.orderList.fetchOrders()" />
    <OrderList ref="orderList" />
  </div>
</template>

<script>
import OrderForm from './components/OrderForm.vue'
import OrderList from './components/OrderList.vue'

export default {
  components: { OrderForm, OrderList }
}
</script>
