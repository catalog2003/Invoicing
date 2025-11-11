angular.module('Invoicing').directive('containertype', function () {
    return {
        restrict: 'E',
        scope: {
            onSuccess: '&'
        },
        templateUrl: '/Components/Html/ContainerTypeModel.html',
        controller: function ($scope, $http) {

            // Open Modal
            $scope.openContainerTypeModal = function (model = null) {
                $scope.isEditing = !!model;
                $scope.currentContainerType = model ? angular.copy(model) : {};
                $('#ContainerTypeDetailsModal').modal('show');
            };

            // Save
            $scope.ContainerTypeSave = function () {
                //if (isProcessing) return;
                //isProcessing = true;

                const url = $scope.isEditing ? '/Master/UpdateContainerType/' + $scope.currentCountry.id : '/Master/CreateContainerType';
                $http.post(url, $scope.currentContainerType).then(function (response) {
                    if (response.data.success) {
                        toastr.success('Container Type Added');
                        $scope.onSuccess();
                        $('#ContainerTypeDetailsModal').modal('hide');
                    } else {
                        toastr.error(response.data.message || 'Failed to add type');
                    }
                }, function () {
                    toastr.error('Error while adding');
                });
            };
        },
        link: function (scope, element, attrs, ctrl) {
            if (attrs.trigger) {
                scope.$parent[attrs.trigger] = function (data) {
                    scope.openContainerTypeModal(data);
                };
            }
        }
    };
});
