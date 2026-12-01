export const environment = {
  production: false,
  // Proxied by proxy.conf.json during `npm start` → GraphQL Gateway :5003
  graphqlUrl: '/graphql',
  // Proxied by proxy.conf.json → Notification Service :5004
  signalrHubUrl: '/hubs/notifications',
};
