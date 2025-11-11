angular.module('Invoicing').directive('finaldestination', function () {
    return {
        restrict: 'E',
        scope: {
            onSuccess: '&'
        },
        templateUrl: '/Components/Html/FinalDestinationModel.html',
        controller: function ($scope, $http) {

            // Open Modal
            $scope.openFinalDestinationModal = function (model = null) {
                $scope.isEditing = !!model;
                $scope.currentFinalDestination = model ? angular.copy(model) : {};
                $('#FinalDestinationDetailsModal').modal('show');
            };

            // Save
            $scope.FinalDestinationSave = function () {
                const url = $scope.isEditing
                    ? '/Master/UpdateFinalDestination/' + $scope.currentFinalDestination.id
                    : '/Master/CreateFinalDestination';

                $http.post(url, $scope.currentFinalDestination).then(function (response) {
                    if (response.data.success) {
                        toastr.success('Final Destination Added');
                        $scope.onSuccess();
                        $('#FinalDestinationDetailsModal').modal('hide');
                    } else {
                        toastr.error(response.data.message || 'Failed to add final destination');
                    }
                }, function () {
                    toastr.error('Error while adding');
                });
            };
        },
        link: function (scope, element, attrs, ctrl) {
            if (attrs.trigger) {
                scope.$parent[attrs.trigger] = function (data) {
                    scope.openFinalDestinationModal(data);
                };
            }
        }
    };
});
