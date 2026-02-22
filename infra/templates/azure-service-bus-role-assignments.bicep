//AzureServiceBusDataOwner
param userobjectId string
param serviceBusNamespaceName string
param functionAppNotificationsName string
param functionAppNotificationsIdentityPrincipalId string

resource serviceBusNamespace 'Microsoft.ServiceBus/namespaces@2021-11-01' existing ={
  name: serviceBusNamespaceName
}

resource UserAzureServicBusDataOwner 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: guid('${serviceBusNamespace.name}${functionAppNotificationsName}', '090c5cfd-751d-490a-894a-3ce6f1109419')
  scope: serviceBusNamespace
  properties: {
    roleDefinitionId: subscriptionResourceId('Microsoft.Authorization/roleDefinitions', '090c5cfd-751d-490a-894a-3ce6f1109419')
    principalId: userobjectId
    principalType: 'User'
  }
}

//AzureServiceBusDataReceiverRole
resource functionAppNotificationsAzureServiceBusDataReceiverRole 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: guid('${serviceBusNamespace.name}${functionAppNotificationsName}', '4f6d3b9b-027b-4f4c-9142-0e5a2a2247e0')
  scope: serviceBusNamespace
  properties: {
    principalId: functionAppNotificationsIdentityPrincipalId
    roleDefinitionId: subscriptionResourceId('Microsoft.Authorization/roleDefinitions', '4f6d3b9b-027b-4f4c-9142-0e5a2a2247e0')
    principalType: 'ServicePrincipal'
  }
}

//AzureServiceBusDataSenderRole
resource functionAppNotificationsAzureServiceBusDataSenderRole 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: guid('${serviceBusNamespace.name}${functionAppNotificationsName}', '69a216fc-b8fb-44d8-bc22-1f3c2cd27a39')
  scope: serviceBusNamespace
  properties: {
    principalId: functionAppNotificationsIdentityPrincipalId
    roleDefinitionId: subscriptionResourceId('Microsoft.Authorization/roleDefinitions', '69a216fc-b8fb-44d8-bc22-1f3c2cd27a39')
    principalType: 'ServicePrincipal'
  }
}
