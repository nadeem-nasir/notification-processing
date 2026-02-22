@description('The location where we will deploy our resources to. Default is the location of the resource group')
param location string 
param serviceBusName string
param topicName string
param  queueName string
param topicSubscriptions array =[]

resource serviceBusNamespace 'Microsoft.ServiceBus/namespaces@2021-11-01' = {
  name: serviceBusName
  location: location
  sku: {
    name: 'Standard'
  }
  identity: {
    type: 'SystemAssigned'
  }
}

resource topic 'Microsoft.ServiceBus/namespaces/topics@2021-11-01' = {
  name: topicName
  parent: serviceBusNamespace
}

resource serviceBusQueue 'Microsoft.ServiceBus/namespaces/queues@2021-11-01' = {
  parent: serviceBusNamespace
  name: queueName
}
resource subscriptionResource 'Microsoft.ServiceBus/namespaces/topics/subscriptions@2021-11-01' =  [for sub in topicSubscriptions : {
  name: sub
  parent: topic
  properties:{
    filterType:'SqlFilter'
    sqlFilter: {
      sqlExpression: 'NotificationsChannelType=${sub}'
      requiresPreprocessing: false
    }
  }
}]


output name string = serviceBusNamespace.name
output id string = serviceBusNamespace.id
